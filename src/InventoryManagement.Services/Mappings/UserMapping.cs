
using InventoryManagement.Repositories.Entities;
using InventoryManagement.Services.Models.User;

namespace InventoryManagement.Services.Mappings
{
    public static class UserMapping
    {
        public static User MapToUser(this CreateUserRequest request)
        {
            return new User
            {
                CodUsu = request.CodUsu,
                UserName = request.UserName,
                Email = request.Email.ToLower(),
                Password = request.Password,
                Active = request.Active.ToUpper(),
                Login = request.Login.ToUpper(),
                Role = new Role
                {
                    CodRole = request.CodRole,
                    Description = string.Empty
                }
            };
        }

        public static ListUserResult MapToListUserResult(this User user)
        {
            return new ListUserResult
            {
                CodUsu = user.CodUsu,
                UserName = user.UserName,
                Email = user.Email,
                Active = user.Active,
                Login = user.Login,
                CodRole = user.Role.CodRole,
                RoleName = user.Role.Description
            };
        }

        public static User MapToUser(this EditUserRequest request)
        {
            return new User
            {
                CodUsu = request.CodUsu,
                UserName = request.UserName,
                Email = request.Email.ToLower(),
                Password = request.Password,
                Active = request.Active.ToUpper(),
                Login = request.Login.ToUpper(),
                Role = new Role
                {
                    CodRole = request.CodRole,
                    Description = string.Empty
                }
            };
        }
    }
}
