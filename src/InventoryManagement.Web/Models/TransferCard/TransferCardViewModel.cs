namespace InventoryManagement.Web.Models.TransferCard
{
    public class TransferCardViewModel
    {
        public int? CodTransf { get; set; }

        public string? Status { get; set; }

        public string? Description { get; set; }

        public string? Origin { get; set; }

        public string? Destination { get; set; }

        public decimal? Quantity { get; set; }

        public string? Volume { get; set; }

        public DateTime? DhMov { get; set; }
    }
}
