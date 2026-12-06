
using InventoryManagement.Repositories.Entities;

namespace InventoryManagement.Services.Models.User
{
    public class CreateUserRequest
    {
        public int CodUsu { get; set; }

        public required string UserName { get; set; }

        public required string Email { get; set; }

        public required string Password { get; set; }

        public required string Active { get; set; }

        public required string Login { get; set; }

        public required int CodRole { get; set; }
    }
}
