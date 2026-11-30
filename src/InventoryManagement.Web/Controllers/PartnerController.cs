using InventoryManagement.Services;
using InventoryManagement.Web.Mappings;
using InventoryManagement.Web.Models.Partner;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventoryManagement.Web.Controllers
{
    [Route("partner")]
    [Authorize]

    public class PartnerController : Controller
    {
        private readonly IPartnerService _partnerService;

        public PartnerController(IPartnerService partnerService)
        {
            _partnerService = partnerService;
        }


        [Route("create")]
        public IActionResult Create()
        {
            LoadSelect();
            return View();
        }

        [Route("create")]
        [HttpPost]
        public IActionResult Create(CreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                LoadSelect();
                return View(model);
            }

            var result = _partnerService.Create(model.MaptToPartnerRequest());

            if (!result.Sucess)
            {
                ViewData["Erro"] = result.ErroMenssage;
                LoadSelect();
                return View(model);
            }

            return RedirectToAction("List", "Partner");
        }

        [Route("list")]
        public IActionResult List()
        {
            var listPartners = _partnerService.List();
            var listResult = listPartners?.Select(p => p.MapToListViewModel()).ToList();
            return View(listResult);
        }

        private void LoadSelect()
        {
            ViewBag.TypePerson = GetTypePerson();
        }

        private List<SelectListItem> GetTypePerson()
        {
            return new List<SelectListItem>
            {
                new SelectListItem
                {
                    Value = "F",
                    Text = "Física",
                },

                new SelectListItem
                {
                    Value = "J",
                    Text = "Jurídica"
                }
            };
        }
    }
}
