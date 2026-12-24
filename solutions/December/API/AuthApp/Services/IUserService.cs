using System.Collections.Generic;
using SecureWebApp.Entities;
using SecureWebApp.Dto;

namespace SecureWebApp.Services
{
    public interface IUserService
    {
        AuthResponse? Authenticate(CredentialRequest model);
        AuthResponse Register(User user);

        IEnumerable<User> GetAll();
        User? GetById(int id);
    }
}