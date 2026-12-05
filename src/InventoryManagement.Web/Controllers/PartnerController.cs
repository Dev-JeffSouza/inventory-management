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
            LoadSelects();
            return View();
        }

        [Route("create")]
        [HttpPost]
        public IActionResult Create(CreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                LoadSelects();
                return View(model);
            }

            var result = _partnerService.Create(model.MaptToPartnerRequest());

            if (!result.Sucess)
            {
                ViewData["Erro"] = result.ErroMenssage;
                LoadSelects();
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

        [Route("edit/{codParc}")]
        public IActionResult Edit(int codParc)
        {
            var partner = _partnerService.GetById(codParc);
            var model = partner?.MapToEditViewModel();
            LoadSelects(model!.TypePerson, model!.Active);

            return View(model);
        }

        [Route("edit/{codParc}")]
        [HttpPost]
        public IActionResult Edit(EditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                LoadSelects(model.TypePerson, model.Active);
                return View(model);
            }
            ;

            var result = _partnerService.Edit(model.MapToEditPartnerRequest());

            if (!result.Sucess)
            {
                ViewData["Erro"] = result.ErroMenssage;
                LoadSelects(model.TypePerson, model.Active);
                return View(model);
            }

            return RedirectToAction("List", "Partner");
        }

        [Route("delete/{codParc}")]
        [HttpPost]
        public IActionResult Delete(int codParc)
        {
            var result = _partnerService.Delete(codParc);

            if (!result.Sucess)
            {
                TempData["Erro"] = result.ErroMenssage;
                return RedirectToAction("Edit", "Partner", new { codParc });
            }

            return RedirectToAction("List", "Partner");
        }

        private void LoadSelects(string? selectedType = null, string? selectedActive = null)
        {
            ViewBag.TypePerson = GetTypePerson(selectedType);
            ViewBag.Active = GetActive(selectedActive);
        }

        private List<SelectListItem> GetTypePerson(string? selectedType = null)
        {
            return new List<SelectListItem>
            {
                new SelectListItem
                {
                    Value = "F",
                    Text = "Física",
                    Selected = selectedType == "F"
                },

                new SelectListItem
                {
                    Value = "J",
                    Text = "Jurídica",
                    Selected = selectedType == "J"
                }
            };
        }

        private List<SelectListItem> GetActive(string? selectedActive = null)
        {
            return new List<SelectListItem>
            {
                new SelectListItem
                {
                    Value = "S",
                    Text = "Sim",
                    Selected = selectedActive == "S"
                },
                new SelectListItem
                {
                    Value = "N",
                    Text = "Não",
                    Selected = selectedActive == "N"
                }
            };
        }
    }
}
