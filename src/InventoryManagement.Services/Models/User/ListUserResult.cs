
namespace InventoryManagement.Services.Models.User
{
    public class ListUserResult
    {
        public int CodUsu { get; set; }

        public required string UserName { get; set; }

        public required string Email { get; set; }

        public required string Password { get; set; }

        public required string Active { get; set; }

        public required string Login { get; set; }

        public int CodRole { get; set; }

        public required string RoleName { get; set; }
    }
}
