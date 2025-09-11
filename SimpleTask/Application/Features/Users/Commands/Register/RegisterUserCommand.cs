using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Application.Users.Register
{
    public record RegisterUserCommand
    {
        public required string Email { get; init; }
        public required string Username { get; init; }
        public required string Password { get; init; }
    }
}
