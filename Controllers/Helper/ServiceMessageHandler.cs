using UserManag.Models.Enum;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using UpdateStatus = UserManag.Models.Enum.UpdateStatus;

namespace UserManag.Controllers.Helper
{
    public static class ServiceMessageHandler
    {
        public static ActionResult HandleUpdateStatus(UpdateStatus status, object? data = null, string? customMessage = null)
        {
            return status switch
            {
                UpdateStatus.Success => new OkObjectResult(new
                {
                    Status = "Success",
                    Data = data,
                    Message = customMessage ?? "Update completed successfully"
                }),

                UpdateStatus.NoChanges => new OkObjectResult(new
                {
                    Status = "NoChanges",
                    Message = customMessage ?? "No changes were made"
                }),

                UpdateStatus.NotFound => new NotFoundObjectResult(new
                {
                    Status = "NotFound",
                    Message = customMessage ?? "The requested resource was not found"
                }),

                UpdateStatus.ConcurrencyConflict => new ConflictObjectResult(new
                {
                    Status = "ConcurrencyConflict",
                    Message = customMessage ?? "Concurrency conflict detected"
                }),

                UpdateStatus.DatabaseError => new ObjectResult(new
                {
                    Status = "DatabaseError",
                    Message = customMessage ?? "A database error occurred"
                })
                { StatusCode = StatusCodes.Status503ServiceUnavailable },

                UpdateStatus.InternalServerError => new ObjectResult(new
                {
                    Status = "InternalServerError",
                    Message = customMessage ?? "An internal server error occurred"
                })
                { StatusCode = StatusCodes.Status500InternalServerError },

                UpdateStatus.UnableToUpdateDueToExistingData => new ObjectResult(new
                {
                    Status = "Data Consolidation Error",
                    Message = customMessage ?? "Record Al Ready Exist,  Check with Administrator, or create a Request on the time from Profile!"
                })
                { StatusCode = StatusCodes.Status500InternalServerError },


                _ => new ObjectResult(new
                {
                    Status = "UnknownError",
                    Message = customMessage ?? "An unknown error occurred"
                })
                { StatusCode = StatusCodes.Status500InternalServerError }
            };
        }

        public static ActionResult HandleDeleteStatus(DeleteStatus status, string? customMessage = null)
        {
            return status switch
            {
                DeleteStatus.Success => new OkObjectResult(new
                {
                    Status = "Success",
                    Message = customMessage ?? "Delete completed successfully"
                }),

                DeleteStatus.NotFound => new NotFoundObjectResult(new
                {
                    Status = "NotFound",
                    Message = customMessage ?? "The requested resource was not found"
                }),

                DeleteStatus.ConcurrencyConflict => new ConflictObjectResult(new
                {
                    Status = "ConcurrencyConflict",
                    Message = customMessage ?? "Concurrency conflict detected"
                }),

                DeleteStatus.ConstraintViolation => new BadRequestObjectResult(new
                {
                    Status = "ConstraintViolation",
                    Message = customMessage ?? "Cannot delete due to existing references"
                }),

                DeleteStatus.Forbidden => new ObjectResult(new
                {
                    Status = "Forbidden",
                    Message = customMessage ?? "You don't have permission to delete this resource"
                })
                { StatusCode = StatusCodes.Status403Forbidden },

                DeleteStatus.DatabaseError => new ObjectResult(new
                {
                    Status = "DatabaseError",
                    Message = customMessage ?? "A database error occurred"
                })
                { StatusCode = StatusCodes.Status503ServiceUnavailable },

                DeleteStatus.Unauthorized => new UnauthorizedObjectResult(new
                {
                    Status = "Unauthorized",
                    Message = customMessage ?? "Authentication required"
                }),

                _ => new ObjectResult(new
                {
                    Status = "UnknownError",
                    Message = customMessage ?? "An unknown error occurred"
                })
                { StatusCode = StatusCodes.Status500InternalServerError }
            };
        }

        public static ActionResult HandleInsertStatus(InsertStatus status, object? data = null, string? customMessage = null)
        {
            return status switch
            {
                InsertStatus.Success => new OkObjectResult(new
                {
                    Status = "Success",
                    Data = data,
                    Message = customMessage ?? "Operation completed successfully"
                }),

                InsertStatus.Created => new ObjectResult(new
                {
                    Status = "Created",
                    Data = data,
                    Message = customMessage ?? "Resource created successfully"
                })
                { StatusCode = StatusCodes.Status201Created },

                InsertStatus.Updated => new OkObjectResult(new
                {
                    Status = "Updated",
                    Data = data,
                    Message = customMessage ?? "Resource updated successfully"
                }),

                InsertStatus.Deleted => new OkObjectResult(new
                {
                    Status = "Deleted",
                    Message = customMessage ?? "Resource deleted successfully"
                }),

                InsertStatus.NotFound => new NotFoundObjectResult(new
                {
                    Status = "NotFound",
                    Message = customMessage ?? "The requested resource was not found"
                }),

                InsertStatus.DuplicateEntry => new ConflictObjectResult(new
                {
                    Status = "DuplicateEntry",
                    Message = customMessage ?? "Duplicate entry detected"
                }),

                InsertStatus.NoChanges => new OkObjectResult(new
                {
                    Status = "NoChanges",
                    Message = customMessage ?? "No changes were made"
                }),

                InsertStatus.ConcurrencyConflict => new ConflictObjectResult(new
                {
                    Status = "ConcurrencyConflict",
                    Message = customMessage ?? "Concurrency conflict detected"
                }),

                InsertStatus.ConstraintViolation => new BadRequestObjectResult(new
                {
                    Status = "ConstraintViolation",
                    Message = customMessage ?? "Constraint violation occurred"
                }),

                InsertStatus.Forbidden => new ObjectResult(new
                {
                    Status = "Forbidden",
                    Message = customMessage ?? "You don't have permission to perform this action"
                })
                { StatusCode = StatusCodes.Status403Forbidden },

                InsertStatus.Unauthorized => new UnauthorizedObjectResult(new
                {
                    Status = "Unauthorized",
                    Message = customMessage ?? "Authentication required"
                }),

                InsertStatus.ValidationError => new BadRequestObjectResult(new
                {
                    Status = "ValidationError",
                    Message = customMessage ?? "Validation errors occurred",
                    Errors = data // Expect validation errors in data
                }),

                InsertStatus.RelatedEntityNotFound => new NotFoundObjectResult(new
                {
                    Status = "RelatedEntityNotFound",
                    Message = customMessage ?? "A required related entity was not found"
                }),

                InsertStatus.DatabaseError => new ObjectResult(new
                {
                    Status = "DatabaseError",
                    Message = customMessage ?? "A database error occurred"
                })
                { StatusCode = StatusCodes.Status503ServiceUnavailable },

                _ => new ObjectResult(new
                {
                    Status = "UnknownError",
                    Message = customMessage ?? "An unknown error occurred"
                })
                { StatusCode = StatusCodes.Status500InternalServerError }
            };
        }
    }
}
