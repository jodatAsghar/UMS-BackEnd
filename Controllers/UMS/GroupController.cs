using UserManag.BLogic.AuthManagment;
using UserManag.BLogic.UMS;
using UserManag.Controllers.Helper;
using UserManag.Models.PaginationSample;
using UserManag.Models.UMS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Text.Json;
using static UserManag.BLogic.UMS.BLGroup;

namespace UserManag.Controllers
{
    [Route("api/ums/group")]
    [ApiController]
    public class GroupController : ControllerBase
    {

        private readonly IBLGroup _bl;
        private readonly ILogger<GroupController> _logger;
        public GroupController(ILogger<GroupController> logger, IBLGroup bl)
        {
            _bl = bl;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<PagedList<DTOGroup>>> FetchAll ()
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
        public async Task<ActionResult<PagedList<DTOGroup>>> GetAllData([FromQuery] SearchParams searchParam)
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
        public async Task<ActionResult<DTOGroup>> GetUser(int id)
        {
            var user = await _bl.GetByIdAsync(id);
            if (user == null) return NotFound();
            return user;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGroup(int id, [FromBody] DTOGroup record)
        {
            var result = await _bl.UpdateAsync(record);
            return ServiceMessageHandler.HandleUpdateStatus(result);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteGroup(int id)
        {
            var result = await _bl.DeleteAsync(id);
            return ServiceMessageHandler.HandleDeleteStatus(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateGroup([FromBody] DTOGroup record)
        {
            var (status, entity) = await _bl.AddAsync(record);
            return ServiceMessageHandler.HandleInsertStatus(status, entity);
        }



        [HttpGet("user/{userid}")]
        public async Task<IActionResult> GetGroupUsers(int userId)
        {
            var permissions = await _bl.GetGroupUserAssignmentStatus(userId);
            return Ok(permissions);
        }

        [HttpPost("user")]
        public async Task<IActionResult> AssignGroupUsers(List<DTOGroupAssignment> records)
        {
            var result = await _bl.AssignGroupToUser(records);
            return ServiceMessageHandler.HandleUpdateStatus(result);
        }





    }
}
