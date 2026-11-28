namespace Core.Features.Admin.ApproveBoosterApplication;

public static class Mapping
{
    public static Command ToCommand(Guid boosterApplicationId)
        => new(boosterApplicationId);
}
