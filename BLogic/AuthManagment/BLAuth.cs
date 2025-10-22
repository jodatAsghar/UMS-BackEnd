using UserManag.EFModels;
using UserManag.Models.AuthManagement;
using UserManag.Utils;
using UserManag.Utils.Settings;
using UserManag.Utils;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace UserManag.BLogic.AuthManagment
{

    public interface IBLAuth
    {
        Task<ResponseAuth> AuthenticateUserAsync(DTOAuth authRequest);
        bool ValidateResetPasswordToken(string token);
        Task<bool> SendResetPasswordLinkAsync(DTOValidateResetPasswordEmail request);
        Task<bool> ResetPasswordAsyn(DTOPasswordResetEmail resetPassword);
        Task<bool> ResetPasswordDefaultAsyn(int uid, string password);


    }
    public class BLAuth : IBLAuth
    {

        private readonly UmsContext _context;
        private readonly IHashingUtil _hashingUtil;
        private readonly AuthSettings _authSettings;
        private readonly IDataProtectionProvider _dataProtectionProvider;
        private readonly IEmailUtil _emailUtil;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public BLAuth(
           UmsContext context,
           IHashingUtil hashingUtil,
           IOptions<AuthSettings> options,
           IDataProtectionProvider dataProtectionProvider,
           IEmailUtil emailUtil,
           IWebHostEnvironment hostingEnvironment
       )
        {
            _context = context;
            _hashingUtil = hashingUtil;
            _authSettings = options.Value;
            _dataProtectionProvider = dataProtectionProvider;
            _emailUtil = emailUtil;
            _hostingEnvironment = hostingEnvironment;
        }

        private string GetAuthToken(AppUser user, string authSecret, int daysToExpire)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
            };

            if (user?.Groups != null)
            {
                foreach (var employeeRole in user.Groups)
                {
                    claims.Add(new Claim(ClaimTypes.Role, employeeRole.Name));
                }
            }

            if (user?.Groups != null)
            {
                var permissions = user.Groups
                    .SelectMany(er => er.Permissions)
                    .Select(p => p.Name)
                    .Distinct();

                foreach (var permission in permissions)
                {
                    claims.Add(new Claim("permissions", permission));
                }
            }


            //claims.Add(new Claim(ClaimTypes.Role, user.Role?.Name ?? "None"));

            //if (user?.Role?.Permissions != null)
            //{
            //    claims.AddRange(from permission in user?.Role?.Permissions
            //                    select new Claim("permissions", $"{permission.Name}"));
            //}

            //if (user?.Departments != null)
            //{
            //    claims.AddRange(from departments in user?.Departments
            //                    select new Claim("departments", $"{departments.Id}"));
            //}

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(authSecret));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            var tokenDescripter = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddDays(daysToExpire),
                SigningCredentials = creds
            };

            var tokenHandler = new JwtSecurityTokenHandler();

            var token = tokenHandler.CreateToken(tokenDescripter);

            return tokenHandler.WriteToken(token);
        }
        public async Task<ResponseAuth> AuthenticateUserAsync(DTOAuth authRequest)
        {


            ResponseAuth authResponse = null;

            // Fetch the user along with their roles and permissions
            var dbUser = await _context.AppUsers.Include(x => x.Groups)
                        .ThenInclude(r => r.Permissions)
                .FirstOrDefaultAsync(x => x.Email.ToLower() == authRequest.Email.ToLower());

            if (dbUser != null)
            {
                var passwordHash = _hashingUtil.GetHashedString(authRequest.Password, dbUser.Salt);
                if (dbUser.Passwordhash == passwordHash)
                {
                    int daysToExpire = authRequest.RememberMe
                        ? _authSettings.TokenExpirationRememberMe
                        : _authSettings.TokenExpirationLogin;

                    // Create the auth response
                    authResponse = new ResponseAuth()
                    {
                        UId = dbUser.Id,
                        Email = dbUser.Email,
                        Token = GetAuthToken(dbUser, _authSettings.JWTKey, daysToExpire),
                        // Aggregate roles and permissions
                        Role = dbUser.Groups.Select(er => er.Name).ToList(),
                        Permissions = dbUser.Groups
                            .SelectMany(er => er.Permissions.Select(p => p.Name))
                            .Distinct()
                            .ToList()
                    };
                }
            }

            return authResponse;

        }

        private string GenerateResetToken(int userId)
        {
            var protector = _dataProtectionProvider.CreateProtector(_authSettings.JWTKey);
            // Token expiration (e.g., 1 day)
            var expirationTime = DateTime.UtcNow.AddHours(24);
            // Encode email and expiration time into the token
            var token = protector.Protect($"{userId}|{expirationTime.Ticks}");
            return token;
        }

        public async Task<bool> ResetPasswordAsyn(DTOPasswordResetEmail resetPassword)
        {
            bool requestCompleted = false;
            if (ValidatePasswordToken(resetPassword.Token, out int userId))
            {
                var dbUser = await _context.AppUsers.FirstOrDefaultAsync(x => x.Id == userId);
                if (dbUser != null)
                {
                    string salt = _hashingUtil.GetHashSalt();
                    string passwordHash = _hashingUtil.GetHashedString(resetPassword.Password, salt);
                    dbUser.Salt = salt;
                    dbUser.Passwordhash = passwordHash;
                    await _context.SaveChangesAsync();
                    requestCompleted = true;
                }
            }
            return requestCompleted;
        }

        public async Task<bool> SendResetPasswordLinkAsync(DTOValidateResetPasswordEmail request)
        {
            bool isValidEmail = false;
            var dbUser = await _context.AppUsers.FirstOrDefaultAsync(x => x.Email.ToLower() == request.Email.ToLower());
            if (dbUser != null)
            {
                string token = GenerateResetToken(dbUser.Id);
                request.ResetURL += $"/{token}";
                await _emailUtil.SendResetPasswordLinkEmailAsync(dbUser.Email, request.ResetURL);
                isValidEmail = true;
            }
            return isValidEmail;
        }


        private bool ValidatePasswordToken(string token, out int userId)
        {
            bool isValid = false;
            userId = 0;
            var protector = _dataProtectionProvider.CreateProtector(_authSettings.JWTKey);
            try
            {
                // Decrypt and split the token
                var decryptedToken = protector.Unprotect(token);
                var tokenParts = decryptedToken.Split('|');

                if (tokenParts.Length == 2)
                {
                    userId = int.Parse(tokenParts[0]);
                    var expirationTimeTicks = long.Parse(tokenParts[1]);

                    var expirationTime = new DateTime(expirationTimeTicks, DateTimeKind.Utc);

                    // Check if the token is still valid
                    if (DateTime.UtcNow <= expirationTime)
                    {
                        isValid = true;
                    }
                }
            }
            catch (Exception)
            {
                isValid = false;
            }

            return isValid;
        }
        public bool ValidateResetPasswordToken(string token)
        {
            return ValidatePasswordToken(token, out int userId);
        }


        public async Task<bool> ResetPasswordDefaultAsyn(int uId, string password)
        {
            bool requestCompleted = false;

            string defultPassword = password;

            var dbUser = await _context.AppUsers.FirstOrDefaultAsync(x => x.Id == uId);
            if (dbUser != null)
            {
                string salt = _hashingUtil.GetHashSalt();
                string passwordHash = _hashingUtil.GetHashedString(defultPassword, salt);
                dbUser.Salt = salt;
                dbUser.Passwordhash = passwordHash;
                await _context.SaveChangesAsync();
                requestCompleted = true;
            }

            return requestCompleted;
        }


    }
}
