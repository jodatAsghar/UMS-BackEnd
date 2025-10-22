using UserManag.BLogic;
using UserManag.BLogic.UMS;
using UserManag.Models.PaginationSample;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManag.Models.UMS;
using UserManag.Controllers.Helper;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace UserManag.Controllers.UMS
{
    [Route("api/department")]
    [ApiController]
    public class DeptController : ControllerBase
    {
        // GET: api/<DeptController>

        private readonly IBLDepartment _bl;
        private readonly ILogger<DeptController> _logger;
        public DeptController(ILogger<DeptController> logger, IBLDepartment bl)
        {
            _bl = bl;
            _logger = logger;
        }


        [HttpGet]
        public async Task<ActionResult<PagedList<DTODepartment>>> FetchAll()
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

        [HttpGet("{id}")]
        public async Task<ActionResult<PagedList<DTODepartment>>> GetById(int id)
        {
            try
            {
                var result = await _bl.GetByIdAsync(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching groups");
                return StatusCode(500, "Internal server error");
            }
        }


        [HttpGet("paged")]
        public async Task<ActionResult<PagedList<DTODepartment>>> GetAllData([FromQuery] SearchParams searchParam)
        {
            try
            {
                var result = await _bl.FetchAllPaginated(searchParam);
                Response.AddPaginationHeader(result.MetaData);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching groups");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGroup(int id, [FromBody] DTODepartment record)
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
        public async Task<IActionResult> CreateDepartment([FromBody] DTODepartment record)
        {
            var (status, entity) = await _bl.AddAsync(record);
            return ServiceMessageHandler.HandleInsertStatus(status,entity);
        }


    }
}
