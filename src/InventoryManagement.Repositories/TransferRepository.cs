
namespace InventoryManagement.Repositories
{

    public interface ITransferRepository
    {
      
    }

    public class TransferRepository : BaseRepository, ITransferRepository
    {
        public TransferRepository(string connectionString) : base(connectionString)
        {

        }


    }
}
