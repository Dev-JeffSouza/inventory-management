namespace InventoryManagement.Web.Models.Partner
{
    public class EditViewModel
    {
        public int CodParc { get; set; }

        public required string NameParc { get; set; }

        public string? RazaoSocial { get; set; }

        public required string TypePerson { get; set; }

        public string? Phone { get; set; }

        public string? CpfCnpj { get; set; }

        public required string Active { get; set; }

        public DateTime? DhCad { get; set; }

        public DateTime? Dhalter { get; set; }
    }
}
