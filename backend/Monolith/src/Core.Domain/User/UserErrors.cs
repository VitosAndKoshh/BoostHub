using Core.Abstractions.Errors;

namespace Core.Domain.User;

public static class UserErrors
{
    public static Error InvalidEmail =>
        new (UserCodes.InvalidEmail, ErrorType.Validation, "The email is invalid");

    public static Error InvalidPassword =>
        new (UserCodes.InvalidPassword, ErrorType.Validation, "The password is invalid");

    public static Error InvalidPasswordValidation =>
        new (UserCodes.InvalidPasswordValidation, ErrorType.Validation, "The password confirmation is invalid");

    public static Error InvalidRole =>
        new (UserCodes.InvalidRole, ErrorType.Validation, "The role is invalid");

    public static Error NotFound =>
        new (UserCodes.NotFound, ErrorType.NotFound, "The user was not found");

    public static Error RoleNotFound =>
        new (UserCodes.RoleNotFound, ErrorType.NotFound, "The role was not found");

    public static Error AlreadyExists =>
        new (UserCodes.AlreadyExists, ErrorType.Conflict, "The user already exists");
    
    public static Error InvalidUserId =>
        new(UserCodes.InvalidUserId, ErrorType.Validation, "The user ID is invalid");

    public static Error InvalidRoleId =>
        new(UserCodes.InvalidRoleId, ErrorType.Validation, "The role ID is invalid");

    public static Error RoleAlreadyAssigned =>
        new(UserCodes.RoleAlreadyAssigned, ErrorType.Conflict, "The role is already assigned");
}
