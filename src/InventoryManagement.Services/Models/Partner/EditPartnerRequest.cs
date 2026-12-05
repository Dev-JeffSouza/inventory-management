
namespace InventoryManagement.Services.Models.Partner
{
    public class EditPartnerRequest
    {
        public int CodParc { get; set; }

        public required string NameParc { get; set; }

        public string? RazaoSocial { get; set; }

        public required string TypePerson { get; set; }

        public string? Phone { get; set; }

        public string? CpfCnpj { get; set; }

        public required string Active { get; set; }
    }
}
