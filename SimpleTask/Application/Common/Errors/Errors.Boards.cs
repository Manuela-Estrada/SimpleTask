using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ErrorOr;

namespace Application.Common.Errors
{
    public static partial class Errors
    {
        public static class Boards
        {
            public static Error DuplicateName => Error.Conflict(
                code: "Board.DuplicateName",
                description: "A board with the same name already exists in the organization.");

            public static Error NotFound => Error.NotFound(
                code: "Board.NotFound",
                description: "The board was not found.");

            public static Error UnauthorizedAction => Error.Unauthorized(
                code: "Board.UnauthorizedAction",
                description: "You do not have permission to perform this action on the board.");

            public static Error Inactive => Error.Validation(
                code: "Board.Inactive",
                description: "The board is inactive.");
        }
    }
}
