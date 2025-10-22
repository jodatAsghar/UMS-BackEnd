namespace UserManag.Models.FMS
{
    public class DTOChat
    {
        public int? Id { get; set; }

        public int? associationId { get; set; }

        public string? Comments { get; set; }

        public string? UserInfo { get; set; }

        public DateTime? LogDate { get; set; }

        public string? Status { get; set; }

        public string? Avatar { get; set; }
    }
}
