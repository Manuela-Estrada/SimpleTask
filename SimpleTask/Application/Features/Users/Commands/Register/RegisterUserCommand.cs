using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using ErrorOr;

namespace Application.Users.Register
{
    public record RegisterUserCommand
    (
        string Email,
        string Username,
        string Password
    ) : IRequest<ErrorOr<string>>;
}
