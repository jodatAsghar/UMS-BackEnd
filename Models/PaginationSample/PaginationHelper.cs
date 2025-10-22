using UserManag.Models.PaginationSample;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json;

public static class PaginationHelper
{
    public static async Task<PagedList<T>> GetPagedDataAsync<T>(
        IQueryable<T> query,
        SearchParams searchParams,
        ILogger logger = null) where T : class
    {
        try
        {
            // Validate input parameters
            if (query == null) throw new ArgumentNullException(nameof(query));
            if (searchParams == null) throw new ArgumentNullException(nameof(searchParams));

            // Apply search term filter if exists
            if (!string.IsNullOrEmpty(searchParams.SearchTerm))
            {
                query = ApplySearchTermFilter(query, searchParams.SearchTerm);
            }

            // Parse and apply column filters
            var columnFilters = ParseColumnFilters(searchParams.ColumnFilters);
            if (columnFilters.Count > 0)
            {
                query = ApplyColumnFilters(query, columnFilters);
            }

            // Parse and apply sorting
            var columnSorting = ParseColumnSorting(searchParams.OrderBy);
            if (columnSorting.Count > 0)
            {
                query = ApplySorting(query, columnSorting);
            }

            // Get total count before pagination
            var count = await query.CountAsync();

            // Validate pagination parameters
            searchParams.PageNumber = Math.Max(1, searchParams.PageNumber);
            searchParams.PageSize = Math.Max(1, Math.Min(searchParams.PageSize, 100)); // Limit page size to 100

            // Apply pagination
            var items = await query
                .Skip((searchParams.PageNumber - 1) * searchParams.PageSize)
                .Take(searchParams.PageSize)
                .ToListAsync();

            return new PagedList<T>(items, count, searchParams.PageNumber, searchParams.PageSize);
        }
        catch (Exception ex)
        {
            logger?.LogError(ex, $"Error in pagination helper for {typeof(T).Name}");
            throw new PaginationException("An error occurred while processing pagination", ex);
        }
    }

    private static List<ColumnFilter> ParseColumnFilters(string columnFiltersJson)
    {
        if (string.IsNullOrEmpty(columnFiltersJson))
            return new List<ColumnFilter>();

        try
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<List<ColumnFilter>>(columnFiltersJson, options)
                ?? new List<ColumnFilter>();
        }
        catch (JsonException)
        {
            return new List<ColumnFilter>();
        }
    }

    private static List<ColumnSorting> ParseColumnSorting(string orderByJson)
    {
        if (string.IsNullOrEmpty(orderByJson))
            return new List<ColumnSorting>();

        try
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<List<ColumnSorting>>(orderByJson, options)
                ?? new List<ColumnSorting>();
        }
        catch (JsonException)
        {
            return new List<ColumnSorting>();
        }
    }

    private static IQueryable<T> ApplySearchTermFilter<T>(IQueryable<T> query, string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return query;

        var parameter = Expression.Parameter(typeof(T), "x");
        var searchTermLower = searchTerm.Trim().ToLower();

        // Get all string properties that can be searched
        var stringProperties = typeof(T).GetProperties()
            .Where(p => p.PropertyType == typeof(string) &&
                   p.GetGetMethod() != null &&
                   !p.GetGetMethod().IsStatic);

        if (!stringProperties.Any())
            return query;

        Expression? combinedExpression = null;

        foreach (var property in stringProperties)
        {
            try
            {
                var propertyAccess = Expression.Property(parameter, property);
                var toLowerCall = Expression.Call(propertyAccess, "ToLower", Type.EmptyTypes);
                var containsCall = Expression.Call(toLowerCall, "Contains", Type.EmptyTypes,
                    Expression.Constant(searchTermLower));

                combinedExpression = combinedExpression == null
                    ? containsCall
                    : Expression.OrElse(combinedExpression, containsCall);
            }
            catch
            {
                // Skip properties that can't be used in expressions
                continue;
            }
        }

        if (combinedExpression == null)
            return query;

        var lambda = Expression.Lambda<Func<T, bool>>(combinedExpression, parameter);
        return query.Where(lambda);
    }

    private static IQueryable<T> ApplyColumnFilters<T>(IQueryable<T> query, List<ColumnFilter> columnFilters)
        where T : class
    {
        if (columnFilters == null || columnFilters.Count == 0)
            return query;

        var parameter = Expression.Parameter(typeof(T), "x");
        Expression? combinedExpression = null;

        foreach (var filter in columnFilters)
        {
            if (string.IsNullOrEmpty(filter.id) || string.IsNullOrEmpty(filter.value))
                continue;

            try
            {
                //var property = typeof(T).GetProperty(filter.id);

                var property = typeof(T).GetProperty(
           filter.id,
           BindingFlags.IgnoreCase |  // Ignore case
           BindingFlags.Public |      // Only public properties
           BindingFlags.Instance);

                if (property == null || !property.CanRead)
                    continue;

                var propertyAccess = Expression.Property(parameter, property);
                var filterValue = filter.value.Trim();
                Expression comparison;

                // Handle different property types
                if (property.PropertyType == typeof(string))
                {
                    comparison = BuildStringComparison(propertyAccess, filterValue);
                }
                else if (property.PropertyType == typeof(int) || property.PropertyType == typeof(int?))
                {
                    comparison = BuildNumericComparison<int>(propertyAccess, filterValue);
                }
                else if (property.PropertyType == typeof(DateTime) || property.PropertyType == typeof(DateTime?))
                {
                    comparison = BuildDateTimeComparison(propertyAccess, filterValue);
                }
                else if (property.PropertyType == typeof(bool) || property.PropertyType == typeof(bool?))
                {
                    comparison = BuildBooleanComparison(propertyAccess, filterValue);
                }
                else if (property.PropertyType.IsEnum)
                {
                    comparison = BuildEnumComparison(propertyAccess, filterValue, property.PropertyType);
                }
                else
                {
                    comparison = BuildFallbackComparison(propertyAccess, filterValue);
                }

                combinedExpression = combinedExpression == null
                    ? comparison
                    : Expression.AndAlso(combinedExpression, comparison);
            }
            catch
            {
                // Skip filters that can't be processed
                continue;
            }
        }

       if (combinedExpression == null)
            return query;

        var lambda = Expression.Lambda<Func<T, bool>>(combinedExpression, parameter);
        return query.Where(lambda);
    }

    private static IQueryable<T> ApplySorting<T>(IQueryable<T> query, List<ColumnSorting> columnSorting)
    {
        if (columnSorting == null || columnSorting.Count == 0)
            return query;

        IOrderedQueryable<T>? orderedQuery = null;
        var firstSort = true;

        foreach (var sort in columnSorting)
        {
            if (string.IsNullOrEmpty(sort.id))
                continue;

            var property = typeof(T).GetProperty(sort.id);
            if (property == null || !property.CanRead)
                continue;

            if (firstSort)
            {
                orderedQuery = sort.desc
                    ? query.OrderByDescending(sort.id)
                    : query.OrderBy(sort.id);
                firstSort = false;
            }
            else if (orderedQuery != null)
            {
                orderedQuery = sort.desc
                    ? orderedQuery.ThenByDescending(sort.id)
                    : orderedQuery.ThenBy(sort.id);
            }
        }

        return orderedQuery ?? query;
    }

    #region Comparison Builders
    private static Expression BuildStringComparison(MemberExpression propertyAccess, string filterValue)
    {
        var constant = Expression.Constant(filterValue);
        return Expression.Call(propertyAccess, "Contains", Type.EmptyTypes, constant);
    }

    private static Expression BuildNumericComparison<TNum>(MemberExpression propertyAccess, string filterValue)
        where TNum : struct
    {
        if (string.IsNullOrWhiteSpace(filterValue))
            return Expression.Constant(true);

        //if (typeof(TNum) == typeof(int) && int.TryParse(filterValue, out var intValue))
        //{
        //    var constant = Expression.Constant(intValue);
        //    return Expression.Equal(propertyAccess, constant);
        //}


        if (int.TryParse(filterValue, out var intValue))
        {
            var constant = Expression.Constant(intValue);
            // Handle nullable types
            var propertyType = Nullable.GetUnderlyingType(propertyAccess.Type) ?? propertyAccess.Type;

            if (propertyType == typeof(int))
            {
                return Expression.Equal(
                    Expression.Convert(propertyAccess, typeof(int)),
                    constant);
            }
            // Add other type cases as needed
        }

        return Expression.Constant(false);
    }

    private static Expression BuildDateTimeComparison(MemberExpression propertyAccess, string filterValue)
    {
        if (DateTime.TryParse(filterValue, out var dateValue))
        {
            var constant = Expression.Constant(dateValue);
            return Expression.Equal(propertyAccess, constant);
        }
        return Expression.Constant(false);
    }

    private static Expression BuildBooleanComparison(MemberExpression propertyAccess, string filterValue)
    {
        if (bool.TryParse(filterValue, out var boolValue))
        {
            var constant = Expression.Constant(boolValue);
            return Expression.Equal(propertyAccess, constant);
        }
        return Expression.Constant(false);
    }

    private static Expression BuildEnumComparison(MemberExpression propertyAccess, string filterValue, Type enumType)
    {
        try
        {
            var enumValue = Enum.Parse(enumType, filterValue, true);
            var constant = Expression.Constant(enumValue);
            return Expression.Equal(propertyAccess, constant);
        }
        catch
        {
            return Expression.Constant(false);
        }
    }

    private static Expression BuildFallbackComparison(MemberExpression propertyAccess, string filterValue)
    {
        var toStringCall = Expression.Call(propertyAccess, "ToString", Type.EmptyTypes);
        var constant = Expression.Constant(filterValue);
        return Expression.Call(toStringCall, "Contains", Type.EmptyTypes, constant);
    }
    #endregion
}

public class PaginationException : Exception
{
    public PaginationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}