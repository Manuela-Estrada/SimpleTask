using Application.Users.DTO;
using ErrorOr;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Users.GetById
{
    public record GetUserByIdQuery(Guid id) : IRequest<ErrorOr<UserDTO>>;
}
