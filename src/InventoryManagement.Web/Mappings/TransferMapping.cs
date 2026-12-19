using InventoryManagement.Services.Models.Transfer;
using InventoryManagement.Web.Models.TransferCard;

namespace InventoryManagement.Web.Mappings
{
    public static class TransferMapping
    {
        public static TransferCardViewModel MapToViewModel(this TransferResult transfer)
        {
            return new TransferCardViewModel
            {   CodTransf = transfer.CodTransf,
                Status = transfer.Status,
                Description = transfer.Description,
                Origin = transfer.Origin,
                Destination = transfer.Destination,
                Quantity = transfer.Quantity,
                Volume = transfer.Volume,
                DhMov = transfer.DhMov
            };
        }
    }
}
