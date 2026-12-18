
namespace InventoryManagement.Repositories.Entities
{
    public class Transfer
    {
        public int CodTranf { get; set; }

        public required int CodProd { get; set; }

        public required int CodLocOrig { get; set; }

        public required int CodLocDest { get; set; }

        public required decimal Quantity { get; set; }

        public required string Status { get; set; }

        public string? Observation { get; set; }

        public required int CodUsu { get; set; }

        public required DateTime DhMov { get; set; }

        public DateTime? DhConclusion { get; set; }

    }
}
