using UserManag.EFModels;
using UserManag.Models.Enum;
using UserManag.Models.PaginationSample;
using UserManag.Models.UMS;
using UserManag.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
//using OpenTelemetry.Trace;
using System.Data.Common;
using System.Threading;

namespace UserManag.BLogic.UMS
{
    public interface IBLGroup
    {
        Task<List<DTOGroup>> FetchAll(CancellationToken cancellationToken = default);
        Task<PagedList<DTOGroup>> GetPaginatedAsync(SearchParams searchParams);
        Task<DTOGroup?> GetByIdAsync(int id);
        Task<(InsertStatus Status, AppGroup? Entity)> AddAsync(DTOGroup record);
        Task<UpdateStatus> UpdateAsync(DTOGroup record);
        Task<DeleteStatus> DeleteAsync(int id);
        Task<List<DTOGroupAssignment>> GetGroupUserAssignmentStatus(int userId);
        Task<UpdateStatus> AssignGroupToUser(List<DTOGroupAssignment> grusr);
    }
    public class BLGroup : IBLGroup
    {
        private readonly UmsContext _context;
        private readonly ILogger<BLGroup> _logger;

        public BLGroup(UmsContext context, ILogger<BLGroup> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<(InsertStatus Status, AppGroup? Entity)> AddAsync(DTOGroup record)
        {
            try
            {
                if (await _context.AppGroups.AnyAsync(u => u.Name == record.Name))
                    return (InsertStatus.DuplicateEntry, null);

                var newItem = new AppGroup
                {
                    Name = record.Name,
                    Description = record.Description
                    // Other property mappings
                };

                await _context.AppGroups.AddAsync(newItem);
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
                var user = await _context.AppGroups.FindAsync(id);
                if (user == null)
                    return DeleteStatus.NotFound;

                // Optional business rule check
                //if (user.IsAdmin)
                //    return DeleteStatus.Forbidden;

                _context.AppGroups.Remove(user);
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

        public async Task<List<DTOGroup>> FetchAll(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _context.AppGroups
                    .AsNoTracking() // Add if you don't need change tracking
                    .Select(s => new DTOGroup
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
                return new List<DTOGroup>();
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

        public async Task<PagedList<AppGroup>> FetchAllPaginated(SearchParams searchParams)
        {
            try
            {
                var query = _context.AppGroups.AsQueryable();
                var result = await PaginationHelper.GetPagedDataAsync(query, searchParams);
                return result;

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<DTOGroup?> GetByIdAsync(int id)
        {
            return await _context.AppGroups.Select(s => new DTOGroup
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description

            }).FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<PagedList<DTOGroup>> GetPaginatedAsync(SearchParams searchParams)
        {
            try
            {
                IQueryable<DTOGroup> query = _context.AppGroups
               .Select(s => new DTOGroup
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
                return new PagedList<DTOGroup>(new List<DTOGroup>(), 0,
                       searchParams?.PageNumber ?? 1,
                       searchParams?.PageSize ?? 10);
            }
        }

        public async Task<UpdateStatus> UpdateAsync(DTOGroup record)
        {
            try
            {
                var existing = await _context.AppGroups.FindAsync(record.Id);
                if (existing == null)
                    return UpdateStatus.NotFound;
                existing.Name = record.Name;
                existing.Description = record.Description;
                //existingUser.Isactive = userDto.Isactive;
                _context.AppGroups.Update(existing);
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

        public async Task<List<DTOGroupAssignment>> GetGroupUserAssignmentStatus(int userId)
        {
            return await _context.AppGroups
                .AsNoTracking()
                .OrderBy(p => p.Name)
                .Select(p => new DTOGroupAssignment
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    IsAssigned = p.Users.Any(g => g.Id == userId)
                })
                .ToListAsync();
        }

        public async Task<UpdateStatus> AssignGroupToUser(List<DTOGroupAssignment> grpuserList)
        {
            try
            {

                foreach (var grpuser in grpuserList)
                {
                    if (grpuser.IsAssigned)
                    {
                        var user = await _context.AppUsers
                          .Include(u => u.Groups) // Important for many-to-many
                          .FirstOrDefaultAsync(u => u.Id == grpuser.UserId);
                        if (user == null)
                        {
                            return UpdateStatus.NotFound;
                        }
                        if (!user.Groups.Any(g => g.Id == grpuser.Id))
                        {
                            var group = await _context.AppGroups.FindAsync(grpuser.Id);
                            if (group == null)
                            {
                                return UpdateStatus.NotFound;
                            }

                            user.Groups.Add(group);
                        }
                        
                    }
                    else
                    {
                        var user = await _context.AppUsers
                          .Include(u => u.Groups) // Important for many-to-many
                          .FirstOrDefaultAsync(u => u.Id == grpuser.UserId);
                        if (user.Groups.Any(g => g.Id == grpuser.Id))
                        {
                            var group = await _context.AppGroups.FindAsync(grpuser.Id);
                            if (group == null)
                            {
                                return UpdateStatus.NotFound;
                            }

                            user.Groups.Remove(group);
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
