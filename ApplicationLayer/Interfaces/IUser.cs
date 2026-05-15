using ApplicationLayer.DTOs.UserDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Interfaces
{
    public interface IUser
    {
        public string Login(LoginRequest data);
        public Task Register(RegisterRequest data);
    }
}
