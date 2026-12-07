using InventoryManagement.Repositories;
using InventoryManagement.Repositories.Entities;
using InventoryManagement.Services.Mappings;
using InventoryManagement.Services.Models.User;
using Microsoft.AspNetCore.Identity;


namespace InventoryManagement.Services
{
    public interface IUserService
    {
        CreateUserResult Create(CreateUserRequest request);

        EditUserResult Edit(EditUserRequest request);

        EditUserResult Delete(int codUsu, int currentUserId);

        ValidateLoginResult ValidateLogin(string Login, string Password);

        ListUserResult? GetById(int codUsu);

        IList<ListUserResult>? List();
    }

    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserService(IUserRepository userRepository, IPasswordHasher<User> passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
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

            var userMapped = request.MapToUser();
            userMapped.Password = _passwordHasher.HashPassword(userMapped, request.Password);

            var affectedRows = _userRepository.Insert(userMapped);

            if (affectedRows == 0)
            {
                result.ErroMenssage = "Ocorreu um erro ao criar o usuário.";
                return result;
            }

            result.Sucess = true;
            return result;
        }

        public EditUserResult Edit(EditUserRequest request)
        {
            var result = new EditUserResult();

            var user = _userRepository.GetById(request.CodUsu);

            if (user == null)
            {
                result.ErroMenssage = "Usuário não encontrado.";
                return result;
            }

            if (string.IsNullOrWhiteSpace(request.Login))
            {
                result.ErroMenssage = "O login do usuário é obrigatório.";
                return result;
            }

            user = _userRepository.GetByLogin(request.Login);

            if (user != null && user.CodUsu != request.CodUsu)
            {
                result.ErroMenssage = "O login já está em uso por outro usuário.";
                return result;
            }

            if (string.IsNullOrWhiteSpace(request.UserName))
            {
                result.ErroMenssage = "O nome do usuário é obrigatório.";
                return result;
            }

            if (string.IsNullOrWhiteSpace(request.Email))
            {
                result.ErroMenssage = "O e-mail do usuário é obrigatório.";
                return result;
            }

            if (string.IsNullOrWhiteSpace(request.Active))
            {
                result.ErroMenssage = "O status do usuário é obrigatório.";
                return result;
            }

            var userMapped = request.MapToUser();

            if (!string.IsNullOrWhiteSpace(request.Password))
            {
                userMapped.Password = _passwordHasher.HashPassword(userMapped, request.Password);
            }

            var affectedRows = _userRepository.Update(userMapped);

            if (affectedRows == 0)
            {
                result.ErroMenssage = "Ocorreu um erro ao atualizar o usuário.";
                return result;
            }

            result.Sucess = true;
            return result;
        }

        public EditUserResult Delete(int codUsu, int currentUserId)
        {
            var result = new EditUserResult();

            var user = _userRepository.GetById(codUsu);

            if (user == null)
            {
                result.ErroMenssage = "Usuário não encontrado.";
                return result;
            }

            if (user.CodUsu == currentUserId)
            {
                result.ErroMenssage = "Você não pode excluir seu próprio Acesso!";
                return result;
            }

            var affectedRows = _userRepository.Delete(user.CodUsu);

            if (affectedRows == 0)
            {
                result.ErroMenssage = "Ocorreu um erro ao excluir o usuário.";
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

            if (user.Active == "N")
            {
                result.ErroMenssage = "Sua conta está inativa no momento. Solicite o desbloqueio junto à equipe de TI.";
                return result;
            }

            var VerificationResult = _passwordHasher.VerifyHashedPassword(user, user.Password!, Password);

            if (VerificationResult == PasswordVerificationResult.Failed)
            {
                result.ErroMenssage = "Usuário ou senha inválidos.";
                return result;
            }

            result.codUsu = user.CodUsu;
            result.Role = user.Role.Description;
            result.Sucess = true;
            return result;
        }

        public ListUserResult? GetById(int codUsu)
        {
            var user = _userRepository.GetById(codUsu);
            return user?.MapToListUserResult();
        }


    }
}
