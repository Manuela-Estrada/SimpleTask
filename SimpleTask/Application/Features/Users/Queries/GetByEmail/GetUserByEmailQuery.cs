using Application.Users.DTO;
using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Users.GetByEmail
{
    public record GetUserByEmailQuery(string email): IRequest<ErrorOr<UserDTO>>;
}
