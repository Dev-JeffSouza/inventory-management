using InventoryManagement.Services;
using InventoryManagement.Web.Enums;
using InventoryManagement.Web.Mappings;
using InventoryManagement.Web.Models.User;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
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
                new(ClaimTypes.NameIdentifier, model.Login)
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
        public IActionResult List()
        {
            var users = _userService.List();
            return View(users?.Select(u => u.MapToListViewModel()).ToList());
        }

        private void LoadSelects(string? selectedRole = null)
        {
            ViewBag.Roles = GetRoles(selectedRole);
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

    }
}
