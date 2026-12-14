using Core.Abstractions.Errors;

namespace Core.Domain.User;

public static class UserErrors
{
    public static Error InvalidEmail =>
        new (UserCodes.InvalidEmail, ErrorType.Validation, "Invalid email.");

    public static Error InvalidPassword =>
        new (UserCodes.InvalidPassword, ErrorType.Validation, "Invalid password.");

    public static Error InvalidPasswordValidation =>
        new (UserCodes.InvalidPasswordValidation, ErrorType.Validation, "Invalid password validation.");

    public static Error InvalidRole =>
        new (UserCodes.InvalidRole, ErrorType.Validation, "Invalid role.");

    public static Error NotFound =>
        new (UserCodes.NotFound, ErrorType.NotFound, "Not found.");

    public static Error RoleNotFound =>
        new (UserCodes.RoleNotFound, ErrorType.NotFound, "Role not found.");

    public static Error AlreadyExists =>
        new (UserCodes.AlreadyExists, ErrorType.Conflict, "Already exists.");
    
    public static Error InvalidUserId =>
        new(UserCodes.InvalidUserId, ErrorType.Validation, "Invalid user id");

    public static Error InvalidRoleId =>
        new(UserCodes.InvalidRoleId, ErrorType.Validation, "Invalid role id");

    public static Error RoleAlreadyAssigned =>
        new(UserCodes.RoleAlreadyAssigned, ErrorType.Conflict, "Role already assigned");
}
