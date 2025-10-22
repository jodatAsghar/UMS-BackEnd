using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace UserManag.Utils
{
    public class CrudExceptionHandler
    {
        public static bool IsDuplicateEntry(DbUpdateException ex)
        {
            return ex.InnerException is SqlException sqlEx &&
                   sqlEx.Number == 2601; // SQL Server unique constraint
        }
        public static bool IsForeignKeyViolation(DbUpdateException ex)
        {
            return ex.InnerException is SqlException sqlEx &&
                   sqlEx.Number == 547; // SQL Server foreign key constraint
        }
        public static bool IsConstraintViolation(DbUpdateException ex)
        {
            return ex.InnerException is SqlException sqlEx &&
                   (sqlEx.Number == 547 /* SQL Server FK constraint */ ||
                    sqlEx.Number == 2601 /* Unique constraint */);
        }
    }
}
