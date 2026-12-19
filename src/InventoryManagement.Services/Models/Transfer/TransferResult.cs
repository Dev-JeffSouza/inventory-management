
namespace InventoryManagement.Services.Models.Transfer
{
    public class TransferResult
    {
        public int CodTransf { get; set; }

        public string? Status { get; set; }

        public int CodProd { get; set; }

        public string? Description { get; set; }

        public int? CodUsu { get; set; }

        public string? NameUser { get; set; }

        public int CodOrigin { get; set; }

        public string? Origin { get; set; }

        public int CodDestination { get; set; }

        public string? Destination { get; set; }

        public decimal? Quantity { get; set; }

        public int CodVol { get; set; }

        public string? Volume { get; set; }

        public DateTime? DhMov { get; set; }
    }
}
