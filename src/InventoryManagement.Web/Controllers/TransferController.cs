using InventoryManagement.Services;
using InventoryManagement.Web.Mappings;
using InventoryManagement.Web.Models.Transfer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventoryManagement.Web.Controllers
{
    [Route("transfer")]
    [Authorize]

    public class TransferController : Controller
    {
        private readonly ITransferService _transferService;
        private readonly IProductService _productService;

        public TransferController(ITransferService transferService, IProductService productService)
        {
            _transferService = transferService;
            _productService = productService;
        }

        [Route("create")]
        public IActionResult Create()
        {
            LoadSelects();
            return View();
        }

        [HttpPost]
        [Route("create")]
        public IActionResult Create(CreateViewModel model)
        {
            var currentUserId = int.Parse(User.FindFirst("Id")!.Value ?? "0");
            model.CodUsu = currentUserId;

            if (!ModelState.IsValid)
            {
                LoadSelects();
                return View(model);
            }

            var result = _transferService.Create(model.MapToRequest());

            if (!result.Sucess)
            {
                LoadSelects();
                ViewData["Erro"] = result.ErroMenssage;
                return View(model);
            }

            return RedirectToAction("Create", "Transfer");
        }

        private void LoadSelects()
        {
            ViewBag.Locations = GetLocations();
            ViewBag.Products = _productService.List();
        }

        private List<SelectListItem> GetLocations()
        {   
            var list = _productService.GetLocation();
            var result = list.Select(l => new SelectListItem
            {
                Value = l.CodLocal.ToString(),
                Text = l.Description

            }).ToList();
            return result;
        }
    }
}
