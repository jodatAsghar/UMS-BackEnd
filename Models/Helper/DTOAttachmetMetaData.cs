namespace UserManag.Models.Helper
{
    public class DTOAttachmetMetaData
    {
        public  int ID { get; set; }
        public string? Attachment { get; set; }
        public string? Name { get; set; }
        public  DateTime? CreatedDate { get; set; }
        public DateOnly? DateInfo { get; set; }
        public  string? Type { get; set; }
    }
}
