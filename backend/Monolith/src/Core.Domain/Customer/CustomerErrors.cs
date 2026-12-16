using Core.Abstractions.Errors;

namespace Core.Domain.Customer;

public static class CustomerErrors
{
    public static Error InvalidAccountId =>
        new (CustomerCodes.InvalidAccountId, ErrorType.Validation, "The account ID is invalid");

    public static Error InvalidStatusTransition =>
        new (CustomerCodes.InvalidStatusTransition, ErrorType.Conflict, "The customer status transition is not allowed");
    
    public static Error NotFound =>
        new (CustomerCodes.NotFound, ErrorType.NotFound, "The customer was not found");
    
    public static Error NotActive =>
        new (CustomerCodes.NotActive, ErrorType.Conflict, "The customer is not active");
    
    public static Error Deactivated =>
        new (CustomerCodes.Deactivated, ErrorType.Conflict, "The customer is deactivated");
    
    public static Error Suspended =>
        new (CustomerCodes.Suspended, ErrorType.Conflict, "The customer is suspended");
    
    public static Error Banned =>
        new (CustomerCodes.Banned, ErrorType.Conflict, "The customer is banned");
}
