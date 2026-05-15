using ApplicationLayer.DTOs.UserDTOs;
using ApplicationLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Services
{
    public class UserService
    {
        private readonly IUser _userRepository;
        public UserService(IUser userRepository)
        {
            this._userRepository = userRepository;
        }
        public string Login(LoginRequest data)
        {
            return _userRepository.Login(data);
        }
        public Task Register(RegisterRequest data)
        {
            return _userRepository.Register(data);
        }
    }
}
