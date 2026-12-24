using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SecureWebApp.Entities;
using SecureWebApp.Dto;

namespace SecureWebApp.Services
{ 
    public class UserService : IUserService
    {
   
        private List<User> _users = new List<User>
        {
            new User { Id = 1, FirstName = "Ganesh", LastName = "Shinde", Username = "ganesh", Password = "test" },
            new User { Id = 2, FirstName = "Ankur", LastName = "Prasad", Username = "ankur", Password = "test" },
            new User { Id = 3, FirstName = "Neha", LastName = "Bhor",    Username = "neha", Password = "test" },
            new User { Id = 4, FirstName = "Vishwambhar", LastName = "Kapre",Username = "vishwambhar", Password = "test" }
        };
   

        public AuthResponse? Authenticate(CredentialRequest model)
        {
            var user = _users.SingleOrDefault(x => x.Username == model.Username && x.Password == model.Password);
            // return null if user not found
            if (user == null) 
            return null;
            return new AuthResponse(user);
        }

       public AuthResponse Register(User user)
        {
            _users.Add(user);
            return new AuthResponse(user);
        }

        public IEnumerable<User> GetAll()
        {
            return _users;
        }

        public User? GetById(int id)
        {
            return _users.FirstOrDefault(x => x.Id == id);
        }
    }
}