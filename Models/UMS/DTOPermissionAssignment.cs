namespace UserManag.Models.UMS
{
    public class DTOPermissionAssignment
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsAssigned { get; set; }
        public int? GroupId { get; set; }
    }
}
