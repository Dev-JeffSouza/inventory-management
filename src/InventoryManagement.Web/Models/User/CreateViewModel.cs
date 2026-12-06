namespace InventoryManagement.Web.Models.User
{
    public class CreateViewModel
    {
        public int CodUsu { get; set; }

        public required string UserName { get; set; }

        public required string Email { get; set; }

        public required string Password { get; set; }

        public required int CodRole { get; set; }

        public required string Login { get; set; }
    }
}
