namespace UserManag.Models.UMS
{
    public class DTOGroupAssignment
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string Description { get; set; }
        public bool IsAssigned { get; set; }

        public int? UserId { get; set; }
    }
}
