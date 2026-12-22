using InventoryManagement.Services.Models.Transfer;
using InventoryManagement.Web.Models.Transfer;
using InventoryManagement.Web.Models.TransferCard;

namespace InventoryManagement.Web.Mappings
{
    public static class TransferMapping
    {
        public static TransferCardViewModel MapToViewModel(this TransferResult transfer)
        {
            return new TransferCardViewModel
            {
                CodTransf = transfer.CodTransf,
                Status = transfer.Status,
                Description = transfer.Description,
                Origin = transfer.Origin,
                Destination = transfer.Destination,
                Quantity = transfer.Quantity,
                Volume = transfer.Volume,
                DhMov = transfer.DhMov
            };
        }

        public static CreateTransferRequest MapToRequest(this CreateViewModel request)
        {
            return new CreateTransferRequest
            {
                CodProd = request.CodProd,
                CodLocOrig = request.CodLocOrig,
                CodLocDest = request.CodLocDest,
                CodUsu = request.CodUsu,
                Quantity = request.Quantity,
                Observation = request.Observation,
                DhMov = request.DhMov,
                DhConclusion = request.DhConclusion,
                Status = request.Status
            };
        }
    }
}
