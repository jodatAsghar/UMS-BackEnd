using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using UserManag.BLogic.AuthManagment;
using UserManag.Models.AuthManagement;

namespace UserManag.Controllers.AuthManagment
{

    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly IBLAuth _authenticationLogic;
        public AuthController(IBLAuth authenticationLogic)
        {
            _authenticationLogic = authenticationLogic;
        }

        [HttpPost("login")]
        public async Task<ActionResult> LoginAsync(DTOAuth request)
        {
            var dbUser = await _authenticationLogic.AuthenticateUserAsync(request);
            return dbUser == null ? Unauthorized() : Ok(dbUser);
        }

        [HttpGet("reset/token/validation/{token}")]
        public ActionResult ValidatePasswordResetToken(string token)
        {
            var isValidToken = _authenticationLogic.ValidateResetPasswordToken(token);
            return !isValidToken ? Unauthorized() : Ok(isValidToken);
        }

        [Authorize(Policy = "UpdatePassword")]
        [HttpPost("reset/password/default")]
        public async Task<ActionResult> ResetDefaultPasswordAsync(DTORestPassword newPassword)
        {

            var requestCompleted = await _authenticationLogic.ResetPasswordDefaultAsyn(newPassword.Id, newPassword.Password);
            return !requestCompleted ? Unauthorized() : Ok(requestCompleted);
        }

        [HttpPost("reset/email/validation")]
        public async Task<ActionResult> ResetPasswordLinKAsync(DTOValidateResetPasswordEmail request)
        {
            var isValidEmail = await _authenticationLogic.SendResetPasswordLinkAsync(request);
            return !isValidEmail ? NotFound() : Ok(isValidEmail);
        }

        [HttpPost("reset/password")]
        public async Task<ActionResult> ResetUserPasswordAsync(DTOPasswordResetEmail resetPassword)
        {
            var requestCompleted = await _authenticationLogic.ResetPasswordAsyn(resetPassword);
            return !requestCompleted ? Unauthorized() : Ok(requestCompleted);
        }

    }
}
