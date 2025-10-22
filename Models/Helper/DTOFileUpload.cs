using System.Globalization;

namespace UserManag.Models.Helper
{
    public class DTOFileUpload
    {
        public string? Name { get; set; }
        public required IFormFile File { get; set; }
        public required int Id { get; set; }
        public required string Type { get; set; }
        public DateOnly? dateInfo { get; set; }
        public int? createdBy { get; set; }
    }
}
