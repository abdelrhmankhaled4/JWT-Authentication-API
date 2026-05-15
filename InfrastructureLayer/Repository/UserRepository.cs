using ApplicationLayer.DTOs.UserDTOs;
using ApplicationLayer.Interfaces;
using DomainLayer.Model;
using InfrastructureLayer.Data;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureLayer.Repository
{
    public class UserRepository : IUser
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            this._context = context;
        }
        public string Login(LoginRequest data)
        {
           var user = _context.Users.FirstOrDefault(u => u.Username == data.Username && u.Password == data.Password);
            if (user == null)
            {
                throw new Exception("Invalid username or password");
            }
            return user.Role;
        }

        public Task Register(RegisterRequest data)
        {
            var existingUser = _context.Users.FirstOrDefault(u => u.Username == data.Username);
            if (existingUser != null)
            {
                throw new Exception("Username already exists");
            }
            var newUser = data.Adapt<User>();
            _context.Users.Add(newUser);
            _context.SaveChanges();
            return Task.CompletedTask;
        }
    }
}
