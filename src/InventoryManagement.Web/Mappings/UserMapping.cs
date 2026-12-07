using InventoryManagement.Services.Models.User;
using InventoryManagement.Web.Models.User;

namespace InventoryManagement.Web.Mappings
{
    public static class UserMapping
    {
        public static CreateUserRequest MapToCreateRequest(this CreateViewModel request)
        {
            return new CreateUserRequest
            {
                CodUsu = request.CodUsu,
                UserName = request.UserName,
                Email = request.Email,
                Password = request.Password,
                Active = 'S'.ToString(),
                Login = request.Login,
                CodRole = request.CodRole
            };
        }

        public static ListViewModel MapToListViewModel(this ListUserResult result)
        {
            return new ListViewModel
            {
                CodUsu = result.CodUsu,
                UserName = result.UserName,
                Email = result.Email,
                Active = result.Active,
                Login = result.Login,
                CodRole = result.CodRole,
                RoleName = result.RoleName
            };
        }

        public static EditViewModel MapToEditViewModel(this ListUserResult result)
        {
            return new EditViewModel
            {
                CodUsu = result.CodUsu,
                UserName = result.UserName,
                Email = result.Email,
                Password = string.Empty,
                Active = result.Active,
                Login = result.Login,
                CodRole = result.CodRole
            };
        }

        public static EditUserRequest MapToEditRequest(this EditViewModel request)
        {
            return new EditUserRequest
            {
                CodUsu = request.CodUsu,
                UserName = request.UserName,
                Email = request.Email,
                Password = request.Password,
                Active = request.Active,
                Login = request.Login,
                CodRole = request.CodRole
            };
        }
    }
}
