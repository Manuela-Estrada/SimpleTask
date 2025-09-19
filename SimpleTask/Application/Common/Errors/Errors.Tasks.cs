using ErrorOr;

namespace Application.Common.Errors
{
    public static partial class Errors
    {
        public static class Tasks
        {
            public static Error TaskNotFound => Error.NotFound(
                code: "Task.NotFound",
                description: "The task was not found.");

            public static Error TaskAlreadyCompleted => Error.Validation(
                code: "Task.AlreadyCompleted",
                description: "Completed tasks cannot be updated.");

            public static Error InvalidDueDate => Error.Validation(
                code: "Task.InvalidDueDate",
                description: "The due date must be in the future.");

            public static Error EmptyTitle => Error.Validation(
                code: "Task.EmptyTitle",
                description: "The task title cannot be empty.");

            public static Error DuplicateTaskName => Error.Conflict(
                code: "Task.DuplicateName",
                description: "A task with the same title already exists in this board.");

            public static Error UnauthorizedAssignment => Error.Unauthorized(
                code: "Task.UnauthorizedAssignment",
                description: "You are not authorized to assign this member to the task.");

            public static Error UnauthorizedDelete => Error.Unauthorized(
                code: "Task.UnauthorizedDelete",
                description: "Only the task creator can delete this task.");

            public static Error UserIsNotMember => Error.Validation(
                code: "Task.UserIsNotMember",
                description: "You're trying to assign a task to a user outside of the organization, add them first to realize this task");

            public static Error TagLimitExceeded => Error.Validation(
                code: "Task.TagLimitExceeded",
                description: "A task cannot have more than the allowed number of tags.");
        }
    }
}
