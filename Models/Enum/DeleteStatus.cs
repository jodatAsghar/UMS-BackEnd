namespace UserManag.Models.Enum
{
    public enum DeleteStatus
    {
        Success,

        NotFound,

        ConcurrencyConflict,

        ConstraintViolation,

        Forbidden,

        DatabaseError,

        Unauthorized,

        UnknownError
    }
}
