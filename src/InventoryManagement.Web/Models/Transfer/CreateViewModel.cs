
namespace InventoryManagement.Web.Models.Transfer
{
    public class CreateViewModel
    {
        public required int CodProd { get; set; }

        public required int CodUsu { get; set; }

        public required int CodLocOrig { get; set; }

        public required int CodLocDest { get; set; }

        public required decimal Quantity { get; set; }

        public string? Observation { get; set; }

        public required DateTime DhMov { get; set; } = DateTime.Now;

        public required DateTime DhConclusion { get; set; } = DateTime.Now;

        public required string Status { get; set; } = "C";

    }
}
