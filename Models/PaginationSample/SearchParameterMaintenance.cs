namespace UserManag.Models.PaginationSample
{
    public class SearchParameterMaintenance:PaginationParams
    {
        public string? OrderBy { get; set; }
        public string? SearchTerm { get; set; }
        public string? ColumnFilters { get; set; }
        public int? RequestId { get; set; }
    }
}
