namespace UserManag.Models.Helper
{
    public class DTOFilesAttachment
    {
    }

    public class FileUploadResult
    {
        public bool Success { get; set; }
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public string ErrorMessage { get; set; }
    }
}
