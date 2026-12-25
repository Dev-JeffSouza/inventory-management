
using InventoryManagement.Repositories;
using InventoryManagement.Services.Mappings;
using InventoryManagement.Services.Models.Transfer;

namespace InventoryManagement.Services
{   
    public interface ITransferService
    {
        CreateTransferResult Create(CreateTransferRequest request);

       Task<IList<TransferResult>> GetTransfersAsync();
    }

    public class TransferService : ITransferService
    {   
        private readonly ITransferRepository _transferRepository;
        private readonly ILocationService _locationService;

        public TransferService(ITransferRepository transferRepository, ILocationService locationService)
        {
            _transferRepository = transferRepository;
            _locationService = locationService;
        }

        public CreateTransferResult Create(CreateTransferRequest request)
        {
            var result = new CreateTransferResult();

            if (request.CodProd <= 0 ||
                request.CodLocOrig <= 0 ||
                request.CodLocDest <= 0 ||
                request.CodUsu <= 0)
            {
                result.ErroMenssage = "Campos obrigatórios não preenchidos corretamente.";
                return result;
            }

            if (request.Quantity <= 0)
            {
                result.ErroMenssage = "Não é possível transferir saldo zero ou negativo entre locais.";
                return result;
            }

            if (request.CodLocOrig == request.CodLocDest)
            {
                result.ErroMenssage = "Local de origem e destino devem ser diferentes.";
                return result;
            }

            var stock = _transferRepository.VerifyStock(request.CodLocOrig, request.CodProd);

            if(stock == null)
            {
                result.ErroMenssage = "Não há registro de vínculo atual com o Local de origem indicado na transferência para este produto.";
                return result;
            }

            if(stock.Active == "N")
            {
                result.ErroMenssage = "Não é ´possível movimentar Saldo de Estoque Inativo.";
                return result;
            }

            if(stock.Quantity == 0 || stock.Quantity < request.Quantity)
            {
                result.ErroMenssage = "Não há Saldo suficiente no Local de Origem para Transferência pro local de Destino.";
                return result;
            }

            var locDest = _locationService.GetById(request.CodLocDest);

            if(locDest == null)
            {
                result.ErroMenssage = "Erro ao obter Local de Destino.";
                return result;
            }

            if(locDest.Active == "N")
            {
                result.ErroMenssage = "Não foi possível realizar a transferência. O Local de Destino indicado está inativo.";
                return result;
            }

            var resulttransfer = _transferRepository.Create(request.MapToTransfer());

            if(resulttransfer == 0)
            {
                result.ErroMenssage = "Erro ao realizar a transferência entre Locais de Estoque.";
                return result;
            }

            result.Sucess = true;
            return result;

        }

        public async Task<IList<TransferResult>> GetTransfersAsync()
        {
            var transfers = await _transferRepository.GetTransfersAsync();
            return transfers.Select(t => t.MapToResult()).ToList();
        }
    }
}
