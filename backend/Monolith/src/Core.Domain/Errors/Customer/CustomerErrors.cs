using Core.Abstractions.Errors;

namespace Core.Domain.Errors.Customer;

public static class CustomerErrors
{
    public static Error InvalidAccountId =>
        new (CustomerCodes.InvalidAccountId, ErrorType.Validation, "Invalid account id");

    public static Error InvalidStatusTransition =>
        new (CustomerCodes.InvalidStatusTransition, ErrorType.Conflict, "Invalid customer status transition");
    
    public static Error NotFound =>
        new (CustomerCodes.NotFound, ErrorType.NotFound, "Customer not found");
    
    public static Error NotActive =>
        new (CustomerCodes.NotActive, ErrorType.Conflict, "Booster is not active");
    
    public static Error Deactivated =>
        new (CustomerCodes.Deactivated, ErrorType.Conflict, "Booster is deactivated");
    
    public static Error Suspended =>
        new (CustomerCodes.Suspended, ErrorType.Conflict, "Booster is suspended");
    
    public static Error Banned =>
        new (CustomerCodes.Banned, ErrorType.Conflict, "Booster is banned");
}
