using UserManag.BLogic.AuthManagment;
using UserManag.BLogic.UMS;
using UserManag.Controllers.Helper;
using UserManag.EFModels;
using UserManag.Models.Enum;
using UserManag.Models.PaginationSample;
using UserManag.Models.UMS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace UserManag.Controllers.UMS
{
    [Route("api/ums/user")]
    [ApiController]
    public class UserController : ControllerBase
    {

        private readonly IBLUser _ums;
        private readonly ILogger<UserController> _logger;
        public UserController(ILogger<UserController> logger, IBLUser ums)
        {
            _ums = ums;
            _logger = logger;
        }



        [HttpGet("paged")]
        public async Task<ActionResult<PagedList<DTOUser>>> GetAllData([FromQuery] SearchParams searchParam)
        {
            try
            {
                var result = await _ums.GetPaginatedUsersAsync(searchParam);
                Response.AddPaginationHeader(result.MetaData);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching groups");
                return StatusCode(500, "Internal server error");
            }
        }

     
        [Authorize(Policy = "ViewProfile")]
        [HttpGet("{id}")]
        public async Task<ActionResult<DTOUser>> GetUser(int id)
        {
            var user = await _ums.GetByIdAsync(id);
            if (user == null) return NotFound();
            return user;
        }

        [Authorize(Policy = "UpdateProfile")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] DTOUser userDto)
        {
            var result = await _ums.UpdateAsync(userDto);
            return ServiceMessageHandler.HandleUpdateStatus(result);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var result = await _ums.DeleteAsync(id);
            return ServiceMessageHandler.HandleDeleteStatus(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] DTOUser userDto)
        {
            var (status, entity) = await _ums.AddAsync(userDto);
            return ServiceMessageHandler.HandleInsertStatus(status, entity);
        }





    }
}
