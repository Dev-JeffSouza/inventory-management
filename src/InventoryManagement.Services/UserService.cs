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
                result.ErrorMessage = "O nome do usuário é obrigatório.";
                return result;
            }

            if (string.IsNullOrEmpty(request.Email))
            {
                result.ErrorMessage = "O e-mail do usuário é obrigatório.";
                return result;
            }

            if (string.IsNullOrEmpty(request.Password))
            {
                result.ErrorMessage = "A senha do usuário é obrigatória.";
                return result;
            }

            if (string.IsNullOrEmpty(request.Login))
            {
                result.ErrorMessage = "O login do usuário é obrigatório.";
                return result;
            }

            var existingUser = _userRepository.GetByLogin(request.Login);

            if (existingUser != null)
            {
                result.ErrorMessage = "O login já está em uso.";
                return result;
            }

            var userMapped = request.MapToUser();
            userMapped.Password = _passwordHasher.HashPassword(userMapped, request.Password);

            var affectedRows = _userRepository.Insert(userMapped);

            if (affectedRows == 0)
            {
                result.ErrorMessage = "Ocorreu um erro ao criar o usuário.";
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
                result.ErrorMessage = "Usuário não encontrado.";
                return result;
            }

            if (string.IsNullOrWhiteSpace(request.Login))
            {
                result.ErrorMessage = "O login do usuário é obrigatório.";
                return result;
            }

            user = _userRepository.GetByLogin(request.Login);

            if (user != null && user.CodUsu != request.CodUsu)
            {
                result.ErrorMessage = "O login já está em uso por outro usuário.";
                return result;
            }

            if (string.IsNullOrWhiteSpace(request.UserName))
            {
                result.ErrorMessage = "O nome do usuário é obrigatório.";
                return result;
            }

            if (string.IsNullOrWhiteSpace(request.Email))
            {
                result.ErrorMessage = "O e-mail do usuário é obrigatório.";
                return result;
            }

            if (string.IsNullOrWhiteSpace(request.Active))
            {
                result.ErrorMessage = "O status do usuário é obrigatório.";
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
                result.ErrorMessage = "Ocorreu um erro ao atualizar o usuário.";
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
                result.ErrorMessage = "Usuário não encontrado.";
                return result;
            }

            if (user.CodUsu == currentUserId)
            {
                result.ErrorMessage = "Você não pode excluir seu próprio Acesso!";
                return result;
            }

            var affectedRows = _userRepository.Delete(user.CodUsu);

            if (affectedRows == 0)
            {
                result.ErrorMessage = "Ocorreu um erro ao excluir o usuário.";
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
                result.ErrorMessage = "O login é obrigatório.";
                return result;
            }

            if (string.IsNullOrEmpty(Password))
            {
                result.ErrorMessage = "A senha é obrigatória.";
                return result;
            }

            var user = _userRepository.GetByLogin(Login);

            if (user == null)
            {
                result.ErrorMessage = "Usuário ou senha inválidos.";
                return result;
            }

            if (user.Active == "N")
            {
                result.ErrorMessage = "Sua conta está inativa no momento. Solicite o desbloqueio junto à equipe de TI.";
                return result;
            }

            var VerificationResult = _passwordHasher.VerifyHashedPassword(user, user.Password!, Password);

            if (VerificationResult == PasswordVerificationResult.Failed)
            {
                result.ErrorMessage = "Usuário ou senha inválidos.";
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
