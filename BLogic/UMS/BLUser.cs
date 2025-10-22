using AutoMapper;
using AutoMapper.QueryableExtensions;
using Azure;
using UserManag.BLogic.AuthManagment;
using UserManag.EFModels;
using UserManag.Models.Enum;
using UserManag.Models.PaginationSample;
using UserManag.Models.UMS;
using UserManag.Utils;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace UserManag.BLogic.UMS
{

    public interface IBLUser
    {
        //List<DTOUser> FetchAll();
        //Task<PagedList<AppUser>> FetchAllPaginated(SearchParams searchParam);
        Task<PagedList<DTOUser>> GetPaginatedUsersAsync(SearchParams searchParams);
        Task<DTOUser?> GetByIdAsync(int id);
        Task<(InsertStatus Status, AppUser? Entity)> AddAsync(DTOUser product);
        Task<UpdateStatus> UpdateAsync(DTOUser product);
        Task<DeleteStatus> DeleteAsync(int id);
    }
    public class BLUser : IBLUser
    {
        private readonly UmsContext _context;
        private readonly ILogger<BLUser> _logger;
        private readonly IMapper _mapper;

        public BLUser(UmsContext context, ILogger<BLUser> logger, IMapper mapper)
        {
            _context = context;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<(InsertStatus Status, AppUser? Entity)> AddAsync(DTOUser userDto)
        {
            try
            {
                // Validate business rules
                if (userDto.Email.Contains("dar.com"))
                    return (InsertStatus.Forbidden, null);

                // Check for existing unique values
                if (await _context.AppUsers.AnyAsync(u => u.Email == userDto.Email))
                    return (InsertStatus.DuplicateEntry, null);

                AppUser newUser = _mapper.Map<AppUser>(userDto);

                await _context.AppUsers.AddAsync(newUser);
                int affectedRows = await _context.SaveChangesAsync();

                return affectedRows > 0
                    ? (InsertStatus.Success, newUser)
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
                var user = await _context.AppUsers.FindAsync(id);
                if (user == null)
                    return DeleteStatus.NotFound;

                // Optional business rule check
                //if (user.IsAdmin)
                //    return DeleteStatus.Forbidden;

                _context.AppUsers.Remove(user);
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

        //public List<DTOUser> FetchAll()
        //{
        //    throw new NotImplementedException();
        //}

        //public async Task<PagedList<AppUser>> FetchAllPaginated(SearchParams searchParams)
        //{
        //    try
        //    {
        //        var query = _context.AppUsers
        //            .ProjectTo<DTOUser>(_mapper.ConfigurationProvider)
        //            .AsQueryable();
        //        var result = await PaginationHelper.GetPagedDataAsync(query, searchParams);
        //        return result;

        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}

        public async Task<DTOUser?> GetByIdAsync(int id)
        {
            return await _context.AppUsers
                .ProjectTo<DTOUser>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<PagedList<DTOUser>> GetPaginatedUsersAsync(SearchParams searchParams)
        {
            try
            {
                IQueryable<DTOUser> query = _context.AppUsers
                    .ProjectTo<DTOUser>(_mapper.ConfigurationProvider)
                    .AsQueryable();
                return await PaginationHelper.GetPagedDataAsync(query, searchParams, _logger);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching paginated users");
                return new PagedList<DTOUser>(new List<DTOUser>(), 0,
                       searchParams?.PageNumber ?? 1,
                       searchParams?.PageSize ?? 10);
            }
        }

        public async Task<UpdateStatus> UpdateAsync(DTOUser userDto)
        {
            try
            {
                var existingUser = await _context.AppUsers.FindAsync(userDto.Id);
                if (existingUser == null)
                    return UpdateStatus.NotFound;
                _mapper.Map(userDto, existingUser);
                existingUser.UpdateDate = DateTime.Now;

                _context.AppUsers.Update(existingUser);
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
