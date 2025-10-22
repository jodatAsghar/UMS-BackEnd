namespace UserManag.Utils.Settings
{
    public class AuthSettings
    {
        public required string JWTKey { get; set; }
        public int TokenExpirationRememberMe { get; set; }
        public int TokenExpirationLogin { get; set; }
    }
}
