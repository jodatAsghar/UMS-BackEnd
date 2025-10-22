namespace UserManag.Models.Enum
{
    public enum UpdateStatus
    {
        Success,
        NoChanges,
        NotFound,
        ConcurrencyConflict,
        DatabaseError,
        UnknownError,
        InternalServerError,
        UnableToUpdateDueToExistingData,
        FileSystemError
    }
}
