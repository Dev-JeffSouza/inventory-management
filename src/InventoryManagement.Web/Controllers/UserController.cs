using InventoryManagement.Services;
using InventoryManagement.Web.Enums;
using InventoryManagement.Web.Mappings;
using InventoryManagement.Web.Models.User;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace InventoryManagement.Web.Controllers
{
    [Route("user")]

    public class UserController : Controller
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [Route("login")]
        public IActionResult Login()
        {
            return View();
        }

        [Route("login")]
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = _userService.ValidateLogin(model.Login, model.Password);

            if (!result.Sucess)
            {
                ModelState.AddModelError(string.Empty, result.ErroMenssage!);
                return View(model);
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, model.Login), 
                new(ClaimTypes.Role, result.Role!.ToLower()),
                new("Id", result.codUsu.ToString()!)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties
            {
                AllowRefresh = true,
                IsPersistent = true
            };

            HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity), authProperties);

            return RedirectToAction("Index", "Home");
        }

        [Route("logout")]
        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "User");
        }

        [Route("create")]
        [Authorize(Roles = "administrador")]

        public IActionResult Create()
        {
            LoadSelects();
            return View();
        }

        [Route("create")]
        [HttpPost]
        [Authorize(Roles = "administrador")]

        public IActionResult Create(CreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                LoadSelects();
                return View(model);
            }

            var result = _userService.Create(model.MapToCreateRequest());

            if (!result.Sucess)
            {
                ViewData["Erro"] = result.ErroMenssage;
                LoadSelects();
                return View(model);
            }
            return RedirectToAction("Index", "Home");
        }

        [Route("list")]
        [Authorize(Roles = "administrador")]

        public IActionResult List()
        {
            var users = _userService.List();
            return View(users?.Select(u => u.MapToListViewModel()).ToList());
        }

        [Route("edit/{codUsu}")]
        [Authorize(Roles = "administrador")]

        public IActionResult Edit(int codUsu)
        {
            var user = _userService.GetById(codUsu);

            if (user == null)
            {
                TempData["Erro"] = "Erro ao obter usuário.";
                return RedirectToAction("List", "User");
            }

            LoadSelects(user.CodRole.ToString(), user.Active);
            return View(user.MapToEditViewModel());
        }

        [Route("edit/{codUsu}")]
        [HttpPost]
        [Authorize(Roles = "administrador")]

        public IActionResult Edit(EditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                LoadSelects(model.CodRole.ToString(), model.Active);
                return View(model);
            }
            var result = _userService.Edit(model.MapToEditRequest());

            if (!result.Sucess)
            {
                TempData["Erro"] = result.ErroMenssage;
                return RedirectToAction("Edit", new { codUsu = model.CodUsu });
            }
            return RedirectToAction("List", "User");
        }

        [Route("delete/{codUsu}")]
        [HttpPost]
        [Authorize(Roles = "administrador")]

        public IActionResult Delete(int codUsu)
        {   
            var currentUserId = int.Parse(User.FindFirst("Id")!.Value ?? "0");
            var result = _userService.Delete(codUsu, currentUserId);

            if (!result.Sucess)
            {
                TempData["Erro"] = result.ErroMenssage;
                return RedirectToAction("Edit", new { codUsu });
            }

            return RedirectToAction("List", "User");
        }

        private void LoadSelects(string? selectedRole = null, string? selectedActive = null)
        {
            ViewBag.Roles = GetRoles(selectedRole);
            ViewBag.Active = GetActive(selectedActive);
        }

        private List<SelectListItem> GetRoles(string? selectedRole = null)
        {
            return new List<SelectListItem>
            {
                new SelectListItem
                {
                    Value = ((int)Role.Administrador).ToString(),
                    Text = Role.Administrador.ToString(),
                    Selected = selectedRole == ((int)Role.Administrador).ToString()
                },

                new SelectListItem
                {
                    Value = ((int)Role.Operador).ToString(),
                    Text = Role.Operador.ToString(),
                    Selected = selectedRole == ((int)Role.Operador).ToString()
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
