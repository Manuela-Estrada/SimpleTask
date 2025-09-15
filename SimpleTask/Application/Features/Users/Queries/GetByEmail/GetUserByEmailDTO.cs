using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Users.GetByEmail
{
    public record GetUserByEmailDTO
    (
        Guid UserId,
        string Username,
        string Email
    );
}
