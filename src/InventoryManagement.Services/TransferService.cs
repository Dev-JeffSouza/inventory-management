
using InventoryManagement.Repositories;
using InventoryManagement.Services.Mappings;
using InventoryManagement.Services.Models.Transfer;

namespace InventoryManagement.Services
{   
    public interface ITransferService
    {
       Task<IList<TransferResult>> GetTransfersAsync(int limit);
    }

    public class TransferService : ITransferService
    {   
        private readonly ITransferRepository _transferRepository;

        public TransferService(ITransferRepository transferRepository)
        {
            _transferRepository = transferRepository;   
        }

        public async Task<IList<TransferResult>> GetTransfersAsync(int limit)
        {
            var transfers = await _transferRepository.GetTransfersAsync(limit);
            return transfers.Select(t => t.MapToResult()).ToList();
        }
    }
}
