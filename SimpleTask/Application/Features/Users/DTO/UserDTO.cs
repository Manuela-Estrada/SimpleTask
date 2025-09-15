using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Users.DTO
{
    public record UserDTO
    (
        Guid UserId,
        string Username,
        string Email,
        bool IsActive
    );
}
