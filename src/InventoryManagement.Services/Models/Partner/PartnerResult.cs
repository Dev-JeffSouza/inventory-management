
namespace InventoryManagement.Services.Models.Partner
{
    public class PartnerResult
    {
        public int CodParc { get; set; }

        public required string NameParc { get; set; }

        public string? RazaoSocial { get; set; }

        public string? TypePerson { get; set; }

        public string? Phone { get; set; }

        public string? CpfCnpj { get; set; }

        public string? Active { get; set; }

        public DateTime? DhCad { get; set; }

        public DateTime? Dhalter { get; set; }
    }
}
