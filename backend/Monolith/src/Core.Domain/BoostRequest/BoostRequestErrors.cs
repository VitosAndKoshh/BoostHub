using Core.Abstractions.Errors;

namespace Core.Domain.BoostRequest;

public static class BoostRequestErrors
{
    public static Error InvalidCustomerId =>
        new(BoostRequestCodes.InvalidCustomerId, ErrorType.Validation, "The customer ID is invalid");

    public static Error InvalidGameId =>
        new(BoostRequestCodes.InvalidGameId, ErrorType.Validation, "The game ID is invalid");

    public static Error InvalidPrice =>
        new(BoostRequestCodes.InvalidPrice, ErrorType.Validation, "The price is invalid");

    public static Error InvalidRatingRange =>
        new(BoostRequestCodes.InvalidRatingRange, ErrorType.Validation, "The rating range is invalid");

    public static Error InvalidDescription =>
        new(BoostRequestCodes.InvalidDescription, ErrorType.Validation, "The description is invalid");

    public static Error InvalidMaxCompletionDuration =>
        new(
            BoostRequestCodes.InvalidMaxCompletionDuration,
            ErrorType.Validation,
            "The maximum completion duration is invalid");

    public static Error RequestAlreadyClosed =>
        new(BoostRequestCodes.RequestAlreadyClosed, ErrorType.Conflict, "The boost request is already closed");

    public static Error RequestAlreadyCancelled =>
        new(BoostRequestCodes.RequestAlreadyCancelled, ErrorType.Conflict, "The boost request is already cancelled");
    
    public static Error InvalidStatus =>
        new(BoostRequestCodes.InvalidStatus, ErrorType.Validation, "The boost request status is invalid");

    public static Error GameNotFound =>
        new(BoostRequestCodes.GameNotFound, ErrorType.NotFound, "The game was not found");
    
    public static Error NotFound =>
        new(BoostRequestCodes.NotFound, ErrorType.NotFound, "The boost request was not found");
}
