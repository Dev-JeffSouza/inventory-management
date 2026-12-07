
namespace InventoryManagement.Services.Models.User
{
    public class ValidateLoginResult : BaseResult
    {
        public int? codUsu { get; set; }

        public string? Role { get; set; }
    }
}
