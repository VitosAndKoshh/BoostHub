namespace Core.Features.Admin.RejectBoosterApplication;

public static class Mapping
{
    public static Command ToCommand(Guid boosterApplicationId, Request request)
        => new(boosterApplicationId, request.RejectionReason);
}
