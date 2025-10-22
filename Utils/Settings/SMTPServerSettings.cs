namespace UserManag.Utils.Settings 
{ 

    public class SMTPServerSettings
    {
        public int Port { get; set; }
        public required string Server { get; set; }
        public required string User { get; set; }
        public required string Password { get; set; }
    }
}
