using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Login
{
    public record LoginCommand(
        string Email,
        string Password
    ) : IRequest<ErrorOr<string>>;
}
