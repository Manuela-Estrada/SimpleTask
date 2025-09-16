using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Organizations.DTO
{
    public record CreateCollabOrganizationDTO
    (
        string Name,
        List<UserInviteDTO> Invites
    );
}
