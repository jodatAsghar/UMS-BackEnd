using UserManag.BLogic.AuthManagment;
using UserManag.BLogic.UMS;
using UserManag.EFModels;
using UserManag.Models.Enum;
using UserManag.Models.PaginationSample;
using UserManag.Models.UMS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using static UserManag.BLogic.UMS.BLGroup;

namespace UserManag.Controllers
{
    [Route("api/ums/permission")]
    [ApiController]
    public class PermissionController : ControllerBase
    {

        private readonly IBLPermission _bl;
        private readonly ILogger<PermissionController> _logger;
        public PermissionController(ILogger<PermissionController> logger, IBLPermission bl)
        {
            _bl = bl;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<PagedList<DTOPermission>>> FetchAll([FromQuery] SearchParams searchParam)
        {
            try
            {
                var result = await _bl.FetchAll();
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching groups");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("paged")]
        public async Task<ActionResult<PagedList<DTOPermission>>> GetAllData([FromQuery] SearchParams searchParam)
        {
            try
            {
                var result = await _bl.GetPaginatedAsync(searchParam);
                Response.AddPaginationHeader(result.MetaData);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching groups");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DTOPermission>> GetPermission(int id)
        {
            var permission = await _bl.GetByIdAsync(id);
            if (permission == null) return NotFound();
            return permission;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePermission(int id, [FromBody] DTOPermission permissionDto)
        {
            var result = await _bl.UpdateAsync(permissionDto);
            switch (result)
            {
                case UpdateStatus.Success:
                    return Ok("Update successful");
                case UpdateStatus.NotFound:
                    return NotFound();
                case UpdateStatus.ConcurrencyConflict:
                    return Conflict();
                default:
                    return NotFound();
            }
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeletePermission(int id)
        {
            var result = await _bl.DeleteAsync(id);
            return result switch
            {
                DeleteStatus.Success => Ok(),
                DeleteStatus.NotFound => NotFound(),
                DeleteStatus.Forbidden => Forbid(),
                DeleteStatus.Unauthorized => Unauthorized(),
                DeleteStatus.ConstraintViolation =>
                    Conflict("Cannot delete due to existing relationships"),
                _ => StatusCode(500, "Error deleting permission")
            };
        }

        [HttpPost]
        public async Task<IActionResult> CreatePermission([FromBody] DTOPermission record)
        {
            var (status, entity) = await _bl.AddAsync(record);

            return status switch
            {
                InsertStatus.Success =>
                    Ok(),
                InsertStatus.DuplicateEntry =>
                    Conflict("User with this email already exists"),
                InsertStatus.ValidationError =>
                    BadRequest(ModelState),
                InsertStatus.Forbidden =>
                    Forbid(),
                InsertStatus.RelatedEntityNotFound =>
                    NotFound("Required related entity not found"),
                _ => StatusCode(500, "Error creating user")
            };
        }

        [HttpGet("permissions/{groupId}")]
        public async Task<IActionResult> GetGroupPermissions(int groupId)
        {
            var permissions = await _bl.GetGroupPermissionAssignmentStatus(groupId);
            return Ok(permissions);
        }

        [HttpPost("permissions")]
        public async Task<IActionResult> AssingPermissionToGroup(List<DTOPermissionAssignment> permGroup)
        {
            var permissions = await _bl.AssignPermissionToGroup(permGroup);
            return Ok(permissions);
        }
    }
}
