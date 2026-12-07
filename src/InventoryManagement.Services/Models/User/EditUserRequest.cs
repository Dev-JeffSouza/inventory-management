
namespace InventoryManagement.Services.Models.User
{
    public class EditUserRequest
    {
        public required int CodUsu { get; set; }

        public required string UserName { get; set; }

        public required string Email { get; set; }

        public string? Password { get; set; }

        public required string Active { get; set; }

        public required string Login { get; set; }

        public required int CodRole { get; set; }
    }
}
