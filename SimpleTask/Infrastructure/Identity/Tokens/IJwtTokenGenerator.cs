using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Identity.Tokens
{
    public interface IJwtTokenGenerator
    {
        TokenResult GenerateToken(
            Guid userId,
            string email,
            string username,
            IEnumerable<Guid> organizationIds
        );
    }
}
