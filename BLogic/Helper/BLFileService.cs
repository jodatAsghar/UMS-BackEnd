//using Azure.Storage.Blobs;
using AutoMapper.QueryableExtensions;
using UserManag.EFModels;
//using UserManag.Models.DarServices;
using UserManag.Models.Enum;
using UserManag.Models.FMS;
using UserManag.Models.Helper;
using UserManag.Utils;
using Microsoft.EntityFrameworkCore;
using System.Formats.Asn1;
using System.IO;
using System.Net.Mail;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.Xml;
using static System.Net.Mime.MediaTypeNames;


namespace UserManag.BLogic.Helper
{

    public interface IBLFileService
    {
        Task<Tuple<string, UpdateStatus>> SaveImage(DTOFileUpload model);
        Task DeleteImage(string imageFileName);

    }

    public class BLFileService : IBLFileService
    {
        private IWebHostEnvironment environment;
        private readonly UmsContext _context;
        private readonly ILogger<BLFileService> _logger;

        public BLFileService(IWebHostEnvironment env, UmsContext context, ILogger<BLFileService> logger)
        {
            this.environment = env;
            _context = context;
            _logger = logger;
        }

        public async Task DeleteImage(string imageFileName)
        {
            var contentPath = this.environment.ContentRootPath;
            var path = Path.Combine(contentPath, $"Uploads", imageFileName);
            if (File.Exists(path))
                File.Delete(path);
        }

        private bool IsFilePath(string response)
        {
            // Simple check for file path patterns
            return !string.IsNullOrEmpty(response) &&
                   (response.Contains("\\") || response.Contains("/") ||
                    response.Contains(".png") || response.Contains(".jpg") ||
                    response.Contains(".jpeg") || response.Contains(".pdf") ||
                    response.Contains(".doc") || response.Contains(".docx"));
        }

        private async Task<FileUploadResult> HandleFileUpload(IFormFile file, int requestId, int questionId)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return new FileUploadResult { Success = false, ErrorMessage = "No file provided" };

                var fileName = Path.GetFileName(file.FileName);
                if (string.IsNullOrEmpty(fileName))
                    return new FileUploadResult { Success = false, ErrorMessage = "Invalid file name" };

                // Validate file type
                var allowedExtensions = new[] { ".png", ".jpg", ".jpeg", ".pdf", ".doc", ".docx" };
                var fileExtension = Path.GetExtension(fileName).ToLower();
                if (!allowedExtensions.Contains(fileExtension))
                    return new FileUploadResult { Success = false, ErrorMessage = "Invalid file type" };

                // Validate file size (5MB limit)
                if (file.Length > 5 * 1024 * 1024)
                    return new FileUploadResult { Success = false, ErrorMessage = "File too large (max 5MB)" };

                var uploadsFolder = Path.Combine(environment.WebRootPath, "uploads", "service-requests");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                // Create a unique filename to avoid conflicts
                var uniqueFileName = $"{requestId}_{questionId}_{Guid.NewGuid()}_{fileName}";
                var fullPath = Path.Combine(uploadsFolder, uniqueFileName);

                // ✅ ACTUALLY SAVE THE FILE
                using (var fileStream = new FileStream(fullPath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                // Return the relative path for storage
                var relativePath = $"/uploads/service-requests/{uniqueFileName}";

                return new FileUploadResult
                {
                    Success = true,
                    FilePath = relativePath,
                    FileName = fileName
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling file upload");
                return new FileUploadResult { Success = false, ErrorMessage = ex.Message };
            }
        }

        public async Task<Tuple<string, UpdateStatus>> SaveImage(DTOFileUpload model)
        {
            try
            {
                var contentPath = this.environment.ContentRootPath;
                // path = "c://projects/productminiapi/uploads" ,not exactly something like that
                var path = Path.Combine(contentPath, "wwwroot/uploads/avatar");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                // Check the allowed extenstions
                var ext = Path.GetExtension(model.File.FileName);
                var allowedExtensions = new string[] { ".jpg", ".png", ".jpeg" };
                if (!allowedExtensions.Contains(ext))
                {
                    string msg = string.Format("Only {0} extensions are allowed", string.Join(",", allowedExtensions));
                    return new Tuple<string, UpdateStatus>("None", UpdateStatus.NoChanges);
                }
                string uniqueString = Guid.NewGuid().ToString();
                // we are trying to create a unique filename here
                var newFileName = uniqueString + ext;
                var fileWithPath = Path.Combine(path, newFileName);
                var stream = new FileStream(fileWithPath, FileMode.Create);
                model.File.CopyTo(stream);
                stream.Close();

                var appUser = _context.AppUsers.Where(w => w.Id == model.Id).FirstOrDefault();
                appUser.Avatar = newFileName;
                _context.AppUsers.Update(appUser);

                int affectedRows = await _context.SaveChangesAsync();
                return affectedRows > 0 ? new Tuple<string, UpdateStatus>(newFileName, UpdateStatus.Success) : new Tuple<string, UpdateStatus>("None", UpdateStatus.NoChanges);

            }
            catch (DbUpdateException ex) when (CrudExceptionHandler.IsConstraintViolation(ex))
            {
                return new Tuple<string, UpdateStatus>("None", UpdateStatus.ConcurrencyConflict);
            }
            catch (DbUpdateException)
            {
                return new Tuple<string, UpdateStatus>("None", UpdateStatus.DatabaseError);
            }
            catch (Exception)
            {
                return new Tuple<string, UpdateStatus>("None", UpdateStatus.UnknownError);
            }
        }

    }

}