
using InventoryManagement.Repositories;

namespace InventoryManagement.Services
{   
    public interface ITransferService
    {
       
    }

    public class TransferService : ITransferService
    {   
        private readonly ITransferRepository _transferRepository;

        public TransferService(ITransferRepository transferRepository)
        {
            _transferRepository = transferRepository;   
        }
    }
}
