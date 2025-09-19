using ErrorOr;

namespace Application.Common.Errors
{
    public static partial class Errors
    {
        public static class Organizations
        {
            public static Error DuplicateName => Error.Conflict(
                code: "Organization.DuplicateName",
                description: "An organization with the same name already exists.");

            public static Error NotFound => Error.NotFound(
                code: "Organization.NotFound",
                description: "The organization was not found.");

            public static Error NoUsersFound => Error.NotFound(
                code: "Organization.NoUsersFound",
                description: "No users found in the organization.");

            public static Error UserAlreadyInOrganization => Error.Conflict(
                code: "Organization.UserAlreadyInOrganization",
                description: "The user is already a member of this organization.");

            public static Error UserNotInOrganization => Error.NotFound(
                code: "Organization.UserNotInOrganization",
                description: "The user does not belong to this organization.");

            public static Error UnauthorizedAction => Error.Unauthorized(
                code: "Organization.UnauthorizedAction",
                description: "You do not have permission to perform this action in the organization.");

            public static Error Inactive => Error.Validation(
                code: "Organization.Inactive",
                description: "The organization is inactive.");
        }
    }
}
