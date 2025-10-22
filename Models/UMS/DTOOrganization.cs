namespace UserManag.Models.UMS
{
    public class DTOOrganization
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? Namear { get; set; }

        public string? CommercialNumber { get; set; }

        public string? Website { get; set; }

        public string? CountryOfOrigin { get; set; }

        public string? ContactInfo { get; set; }

        public DateOnly? CreateDate { get; set; }

        public DateOnly? UpdateDate { get; set; }

        public string? Sector { get; set; }

        public string? PictureUrl { get; set; }
    }
}
