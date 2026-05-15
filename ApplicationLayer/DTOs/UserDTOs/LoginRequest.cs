using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.DTOs.UserDTOs
{
    public sealed record LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
