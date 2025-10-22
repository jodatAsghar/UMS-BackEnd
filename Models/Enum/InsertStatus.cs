namespace UserManag.Models.Enum
{
    public enum InsertStatus
    {
        Success,
        Created,
        Updated,
        Deleted,
        NotFound,
        DuplicateEntry,
        NoChanges,
        ConcurrencyConflict,
        ConstraintViolation,
        Forbidden,
        Unauthorized,
        ValidationError,
        RelatedEntityNotFound,
        DatabaseError,
        UnknownError
    }
}
