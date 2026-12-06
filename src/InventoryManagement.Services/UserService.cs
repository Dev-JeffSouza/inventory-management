using InventoryManagement.Repositories;
using InventoryManagement.Services.Mappings;
using InventoryManagement.Services.Models.User;

namespace InventoryManagement.Services
{
    public interface IUserService
    {   
        CreateUserResult Create(CreateUserRequest request);

        ValidateLoginResult ValidateLogin(string Login, string Password);

        IList<ListUserResult>? List();
    }

    public class UserService : IUserService
    {   
        private readonly IUserRepository _userRepository;

        public UserService (IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public CreateUserResult Create(CreateUserRequest request)
        {
            var result = new CreateUserResult();

            if (string.IsNullOrEmpty(request.UserName))
            {
                result.ErroMenssage = "O nome do usuário é obrigatório.";
                return result;
            }

            if (string.IsNullOrEmpty(request.Email))
            {
                result.ErroMenssage = "O e-mail do usuário é obrigatório.";
                return result;
            }

            if (string.IsNullOrEmpty(request.Password))
            {
                result.ErroMenssage = "A senha do usuário é obrigatória.";
                return result;
            }

            if (string.IsNullOrEmpty(request.Login))
            {
                result.ErroMenssage = "O login do usuário é obrigatório.";
                return result;
            }

            var existingUser = _userRepository.GetByLogin(request.Login);

            if (existingUser != null)
            {
                result.ErroMenssage = "O login já está em uso.";
                return result;
            }

            var affectedRows = _userRepository.Insert(request.MapToUser());

            if(affectedRows == 0)
            {
                result.ErroMenssage = "Ocorreu um erro ao criar o usuário.";
                return result;
            }

            result.Sucess = true;
            return result;
        }

        public IList<ListUserResult>? List()
        {
            var users = _userRepository.List();
            return users?.Select(u => u.MapToListUserResult()).ToList();
        }

        public ValidateLoginResult ValidateLogin(string Login, string Password)
        {
            var result = new ValidateLoginResult();

            if (string.IsNullOrEmpty(Login))
            {
                result.ErroMenssage = "O login é obrigatório.";
                return result;
            }

            if (string.IsNullOrEmpty(Password))
            {
                result.ErroMenssage = "A senha é obrigatória.";
                return result;
            }

            var user = _userRepository.GetByLogin(Login);

            if (user == null)
            {
                result.ErroMenssage = "Usuário ou senha inválidos.";
                return result;
            }

            if(user.Active == "N")
            {
                result.ErroMenssage = "Sua conta está inativa no momento. Solicite o desbloqueio junto à equipe de TI.";
                return result;
            }

            if (user.Password != Password)
            {
                result.ErroMenssage = "Usuário ou senha inválidos.";
                return result;
            }

            result.Sucess = true;
            return result;
        }

        
    }
}
