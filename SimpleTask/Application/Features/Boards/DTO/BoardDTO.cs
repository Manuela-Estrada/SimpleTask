using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Boards.DTO
{
    public record BoardDTO(Guid BoardId, string Name, bool IsActive);
}
