namespace UserManag.Models.AuthManagement
{
    public class ResponseAuth
    {
        public ResponseAuth()
        {
            Permissions = new List<string>();
            //Departments = new List<string>();
        }
        public int? UId { get; set; }
        public required string Email { get; set; }
        public List<string> Role { get; set; }
        public required string Token { get; set; }
        public List<string> Permissions { get; set; }
    }
}
