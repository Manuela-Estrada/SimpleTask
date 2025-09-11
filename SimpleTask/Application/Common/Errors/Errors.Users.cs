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
        public static class Users
        {
            public static Error DuplicateEmail => Error.Conflict(
                code: "User.DuplicateEmail",
                description: "The provided email is already in use.");
            public static Error DuplicateUsername => Error.Conflict(
                code: "User.DuplicateUsername",
                description: "The provided username is already in use.");
            public static Error UserNotFound => Error.NotFound(
                code: "User.NotFound",
                description: "The user was not found.");
            public static Error InvalidCredentials => Error.Unauthorized(
                code: "User.InvalidCredentials",
                description: "The provided credentials are invalid.");
            public static Error UserInactive => Error.Validation(
                code: "User.Inactive",
                description: "The user account is inactive.");
        }
    }
}
