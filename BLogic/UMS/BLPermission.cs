using UserManag.EFModels;
using UserManag.Models.Enum;
using UserManag.Models.PaginationSample;
using UserManag.Models.UMS;
using UserManag.Utils;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using System.Threading;

namespace UserManag.BLogic.UMS
{
    public interface IBLPermission
    {
        Task<List<DTOPermission>> FetchAll(CancellationToken cancellationToken = default);
        Task<PagedList<DTOPermission>> GetPaginatedAsync(SearchParams searchParams);
        Task<DTOPermission?> GetByIdAsync(int id);
        Task<(InsertStatus Status, AppPermission? Entity)> AddAsync(DTOPermission record);
        Task<UpdateStatus> UpdateAsync(DTOPermission record);
        Task<DeleteStatus> DeleteAsync(int id);
        Task<List<DTOPermissionAssignment>> GetGroupPermissionAssignmentStatus(int groupId);
        Task<UpdateStatus> AssignPermissionToGroup(List<DTOPermissionAssignment> grusr);
    }
    public class BLPermission : IBLPermission
    {
        private readonly UmsContext _context;
        private readonly ILogger<BLGroup> _logger;

        public BLPermission(UmsContext context, ILogger<BLGroup> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<(InsertStatus Status, AppPermission? Entity)> AddAsync(DTOPermission record)
        {
            try
            {
                // Validate business rules
                //if (record.Email.Contains("dar.com"))
                //    return (InsertStatus.Forbidden, null);

                // Check for existing unique values
                if (await _context.AppPermissions.AnyAsync(u => u.Name == record.Name))
                    return (InsertStatus.DuplicateEntry, null);

                var newItem = new AppPermission
                {
                    Name = record.Name,
                    Description = record.Description
                    // Other property mappings
                };

                await _context.AppPermissions.AddAsync(newItem);
                int affectedRows = await _context.SaveChangesAsync();

                return affectedRows > 0
                    ? (InsertStatus.Success, newItem)
                    : (InsertStatus.DatabaseError, null);
            }
            catch (DbUpdateException ex) when (CrudExceptionHandler.IsDuplicateEntry(ex))
            {
                return (InsertStatus.DuplicateEntry, null);
            }
            catch (DbUpdateException ex) when (CrudExceptionHandler.IsForeignKeyViolation(ex))
            {
                return (InsertStatus.RelatedEntityNotFound, null);
            }
            catch (Exception ex)
            {
                return (InsertStatus.UnknownError, null);
            }
        }

        public async Task<DeleteStatus> DeleteAsync(int id)
        {
            try
            {
                var user = await _context.AppPermissions.FindAsync(id);
                if (user == null)
                    return DeleteStatus.NotFound;

                // Optional business rule check
                //if (user.IsAdmin)
                //    return DeleteStatus.Forbidden;

                _context.AppPermissions.Remove(user);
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

        public async Task<List<DTOPermission>> FetchAll(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _context.AppPermissions
                    .AsNoTracking() // Add if you don't need change tracking
                    .Select(s => new DTOPermission
                    {
                        Id = s.Id,
                        Name = s.Name,
                        Description = s.Description
                    })
                    .ToListAsync(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Operation was canceled");
                return new List<DTOPermission>();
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

        public async Task<PagedList<AppPermission>> FetchAllPaginated(SearchParams searchParams)
        {
            try
            {
                var query = _context.AppPermissions.AsQueryable();
                var result = await PaginationHelper.GetPagedDataAsync(query, searchParams);
                return result;

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<DTOPermission?> GetByIdAsync(int id)
        {
            return await _context.AppPermissions.Select(s => new DTOPermission
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description

            }).FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<PagedList<DTOPermission>> GetPaginatedAsync(SearchParams searchParams)
        {
            try
            {
                IQueryable<DTOPermission> query = _context.AppPermissions
               .Select(s => new DTOPermission
               {
                   Id = s.Id,
                   Name = s.Name,
                   Description = s.Description
                   // Only map fields you want to expose
               })
               .AsQueryable();
                return await PaginationHelper.GetPagedDataAsync(query, searchParams, _logger);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching paginated users");
                return new PagedList<DTOPermission>(new List<DTOPermission>(), 0,
                       searchParams?.PageNumber ?? 1,
                       searchParams?.PageSize ?? 10);
            }
        }


        public async Task<List<DTOPermissionAssignment>> GetGroupPermissionAssignmentStatus(int groupId)
        {
            return await _context.AppPermissions
                .AsNoTracking()
                .OrderBy(p => p.Name)
                .Select(p => new DTOPermissionAssignment
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    IsAssigned = p.Groups.Any(g => g.Id == groupId)
                })
                .ToListAsync();
        }


        public async Task<UpdateStatus> UpdateAsync(DTOPermission record)
        {
            try
            {
                var existing = await _context.AppPermissions.FindAsync(record.Id);
                if (existing == null)
                    return UpdateStatus.NotFound;
                existing.Name = record.Name;
                existing.Description = record.Description;
                //existingUser.Isactive = userDto.Isactive;
                _context.AppPermissions.Update(existing);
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

        public async Task<UpdateStatus> AssignPermissionToGroup(List<DTOPermissionAssignment> permissionGroupList)
        {
            try
            {

                foreach (var permissionGroup in permissionGroupList)
                {
                    var group = await _context.AppGroups
                  .Include(u => u.Permissions) // Important for many-to-many
                  .FirstOrDefaultAsync(u => u.Id == permissionGroup.GroupId);
                    if (group == null)
                    {
                        return UpdateStatus.NotFound;
                    }

                    if (permissionGroup.IsAssigned)
                    {

                        if (!group.Permissions.Any(g => g.Id == permissionGroup.Id))
                        {
                            var permission = await _context.AppPermissions.FindAsync(permissionGroup.Id);
                            if (permission == null)
                            {
                                return UpdateStatus.NotFound;
                            }

                            group.Permissions.Add(permission);
                        }

                    }
                    else
                    {
                        if (group.Permissions.Any(g => g.Id == permissionGroup.Id))
                        {
                            var existingPermission = group.Permissions.FirstOrDefault(g => g.Id == permissionGroup.Id);
                            if (existingPermission == null)
                            {
                                return UpdateStatus.NotFound;
                            }

                            group.Permissions.Remove(existingPermission);

                        }

                    }

                }
                await _context.SaveChangesAsync();

                return UpdateStatus.Success;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning user to group");
                return UpdateStatus.InternalServerError;
            }

        }


    }
}
