using InventoryManagement.Services;
using InventoryManagement.Web.Mappings;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Web.Components
{
    public class TransferCardViewComponent : ViewComponent
    {   
        private readonly ITransferService _transferService;

        public TransferCardViewComponent(ITransferService transferService)
        {
            _transferService = transferService;
        }

        public async Task<IViewComponentResult> InvokeAsync(int limit)
        {   
            var transfers = await _transferService.GetTransfersAsync(limit);
            return View(transfers.Select(t => t.MapToViewModel()).ToList());
        }
    }
}
