using UserManag.BLogic.Helper;
using UserManag.EFModels;
using UserManag.Models;
using UserManag.Models.UMS;
using UserManag.Models.Helper;
using UserManag.Models.PaginationSample;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace UserManag.Controllers.Helper
{

    [ApiController]
    [Route("api/helper")]
    public class HelperController : ControllerBase
    {

        private readonly ILogger<HelperController> _logger;
        private readonly IBLDDHelper _blHelper;
        private readonly IBLFileService _fileService;

        public HelperController(ILogger<HelperController> logger, IBLDDHelper blHelper, IBLFileService fileService )
        {
            _logger = logger;
            _blHelper = blHelper;
            _fileService = fileService;
        

        }

        [Authorize(Policy = "ViewDropDownLists")]
        [HttpPost("dropdown")]
        public dynamic GetDropDown(List<string> names)
        {
            return _blHelper.GetDropDownlists(names);
        }

        [HttpPost]
        [Route("avatar")]
        public async Task<IActionResult> UploadAsync([FromForm] DTOFileUpload model)
        {
            if (model.File == null || model.File.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            try
            {
                // Get the file name
                var result = await _fileService.SaveImage(model);
                return ServiceMessageHandler.HandleUpdateStatus(result.Item2, result.Item1);

            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

    


    }
}
