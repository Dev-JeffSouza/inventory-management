
using InventoryManagement.Repositories.Entities;
using InventoryManagement.Services.Models.Transfer;

namespace InventoryManagement.Services.Mappings
{
    public static class TransferMapping
    {
        public static TransferResult MapToResult(this Transfer transfer)
        {
            return new TransferResult
            {
                CodTransf = transfer.CodTransf,
                Status = transfer.Status,
                CodProd = transfer.CodProd,
                Description = transfer.Product?.Description,
                CodUsu = transfer.CodUsu,
                NameUser = transfer.User?.UserName,
                CodOrigin = transfer.CodLocOrig,
                Origin = transfer.OrigLocation?.Description,
                CodDestination = transfer.CodLocDest,
                Destination = transfer.DestLocation?.Description,
                Quantity = transfer.Quantity,
                CodVol = transfer.Product!.Codvol,
                Volume = transfer.Product?.Volume?.DescrVol,
                DhMov = transfer.DhMov
            };
        }

        public static Transfer MapToTransfer(this CreateTransferRequest request)
        {
            return new Transfer
            {
                CodProd = request.CodProd,
                CodLocOrig = request.CodLocOrig,
                CodLocDest = request.CodLocDest,
                Quantity = request.Quantity,
                Status = request.Status,
                Observation = request.Observation,
                CodUsu = request.CodUsu,
                DhMov = request.DhMov,
                DhConclusion = request.DhConclusion
            };
        }
    }
}
