using AutoMapper;
using AutoMapper.QueryableExtensions;
using UserManag.EFModels;
using UserManag.Models.Enum;
using UserManag.Models.PaginationSample;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using UserManag.Models.UMS;
using UserManag.Utils;


namespace UserManag.BLogic.UMS
{

    public interface IBLDepartment
    {
        Task<List<DTODepartment>> FetchAll(CancellationToken cancellationToken = default);
        Task<PagedList<DTODepartment>> FetchAllPaginated(SearchParams searchParam);
        Task<PagedList<DTODepartment>> GetPaginatedAsync(SearchParams searchParams);
        Task<DTODepartment?> GetByIdAsync(int id);
        Task<(InsertStatus Status, DTODepartment? Entity)> AddAsync(DTODepartment item);
        Task<UpdateStatus> UpdateAsync(DTODepartment Item);
        Task<DeleteStatus> DeleteAsync(int id);
    }

    public class BLDepartment : IBLDepartment
    {



        private readonly UmsContext _context;
        private readonly ILogger<BLDepartment> _logger;
        private readonly IMapper _mapper;


        public BLDepartment(UmsContext context, ILogger<BLDepartment> logger, IMapper mapper)
        {
            _context = context;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<(InsertStatus Status, DTODepartment? Entity)> AddAsync(DTODepartment item)
        {
            if (await _context.AppDepartments.AnyAsync(u => u.DepartmentName == item.DepartmentName))
                return (InsertStatus.DuplicateEntry, null);

            var newItem = _mapper.Map<AppDepartment>(item);
            newItem.CreatedAt = DateTime.UtcNow;
            newItem.DepartmentId = "Sys";

            await _context.AppDepartments.AddAsync(newItem);
            int affectedRows = await _context.SaveChangesAsync();

            return affectedRows > 0
                ? (InsertStatus.Success, item)
                : (InsertStatus.DatabaseError, null);
        }

        public async Task<DeleteStatus> DeleteAsync(int id)
        {
            try
            {
                var dept = await _context.AppDepartments.FindAsync(id);
                if (dept == null)
                    return DeleteStatus.NotFound;

                // Optional business rule check
                //if (user.IsAdmin)
                //    return DeleteStatus.Forbidden;

                _context.AppDepartments.Remove(dept);
                int affectedRows = await _context.SaveChangesAsync();

                return affectedRows > 0
                    ? DeleteStatus.Success
                    : DeleteStatus.NotFound;
            }
            catch (DbUpdateConcurrencyException)
            {
                return DeleteStatus.ConcurrencyConflict;
            }
            catch (DbUpdateException ex)
            {
                return DeleteStatus.ConstraintViolation;
            }
            catch (Exception)
            {
                return DeleteStatus.UnknownError;
            }
        }

        public async Task<List<DTODepartment>> FetchAll(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _context.AppDepartments
                    .AsNoTracking() // Add if you don't need change tracking
                    .ProjectTo<DTODepartment>(_mapper.ConfigurationProvider)
                    .ToListAsync(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Operation was canceled");
                return new List<DTODepartment>();
            }
            catch (DbException ex)
            {
                _logger.LogError(ex, "Database error while fetching groups");
                throw;
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                _logger.LogError(ex, "Unexpected error while fetching groups");
                throw;
            }
        }

        public async Task<PagedList<DTODepartment>> FetchAllPaginated(SearchParams searchParam)
        {
            try
            {
                IQueryable<DTODepartment> query = _context.AppDepartments
               .ProjectTo<DTODepartment>(_mapper.ConfigurationProvider)
               .AsQueryable();
                return await PaginationHelper.GetPagedDataAsync(query, searchParam, _logger);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching paginated users");
                return new PagedList<DTODepartment>(new List<DTODepartment>(), 0,
                       searchParam?.PageNumber ?? 1,
                       searchParam?.PageSize ?? 10);
            }
        }

        public async Task<DTODepartment?> GetByIdAsync(int id)
        {

            return await _context.AppDepartments
                .ProjectTo<DTODepartment>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(u => u.Id == id);
                    
        }

        public Task<PagedList<DTODepartment>> GetPaginatedAsync(SearchParams searchParams)
        {
            throw new NotImplementedException();
        }

        public async Task<UpdateStatus> UpdateAsync(DTODepartment record)
        {
            try
            {
                var existing = await _context.AppDepartments.FindAsync(record.Id);
                if (existing == null)
                    return UpdateStatus.NotFound;
                existing.UpdatedAt = DateTime.Now;
                existing.Description = record.Description;
                existing.ContactPhone = record.ContactPhone;
                existing.ContactEmail = record.ContactEmail;
                existing.DepartmentCode = record.DepartmentCode;
                existing.DepartmentName = record.DepartmentName;
                existing.Description = record.Description;

                //existingUser.Isactive = userDto.Isactive;
                _context.AppDepartments.Update(existing);
                int affectedRows = await _context.SaveChangesAsync();
                return affectedRows > 0 ? UpdateStatus.Success : UpdateStatus.NoChanges;
            }
            catch (DbUpdateException ex) when (CrudExceptionHandler.IsConstraintViolation(ex))
            {
                return UpdateStatus.ConcurrencyConflict;
            }
            catch (DbUpdateException)
            {
                return UpdateStatus.DatabaseError;
            }
            catch (Exception)
            {
                return UpdateStatus.UnknownError;
            }
        }
    }
}
