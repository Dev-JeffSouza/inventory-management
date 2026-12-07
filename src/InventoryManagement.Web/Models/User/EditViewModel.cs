namespace InventoryManagement.Web.Models.User
{
    public class EditViewModel
    {
        public int CodUsu { get; set; }

        public required string UserName { get; set; }

        public required string Email { get; set; }

        public string? Password { get; set; }

        public required string Active { get; set; }

        public required string Login { get; set; }

        public int CodRole { get; set; }

    }
}
