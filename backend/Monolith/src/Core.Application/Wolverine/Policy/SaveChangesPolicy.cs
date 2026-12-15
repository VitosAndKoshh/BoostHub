using Core.Abstractions.Results;
using Core.Application.Wolverine.Actions;
using JasperFx;
using JasperFx.CodeGeneration;
using JasperFx.CodeGeneration.Frames;
using Wolverine.Configuration;
using Wolverine.Runtime.Handlers;

namespace Core.Application.Wolverine.Policy;

public sealed class SaveChangesPolicy : IHandlerPolicy
{
    public void Apply(
        IReadOnlyList<HandlerChain> chains,
        GenerationRules rules,
        IServiceContainer container)
    {
        foreach (var chain in chains)
        {
            if (chain.MessageType.Name != "Command")
                continue;

            var results = chain.ReturnVariablesOfType<ResultBase>();

            foreach (var result in results)
            {
                var action = new ReturnVariableAction
                {
                    Description = "Save changes and cascade result"
                };

                var saveChanges = new MethodCall(
                    typeof(SaveChangesAction),
                    nameof(SaveChangesAction.ExecuteAsync));

                saveChanges.Arguments[0] = result;

                action.Frames.Add(saveChanges);
                action.Frames.Add(new CaptureCascadingMessages(result));

                result.UseReturnAction(action);
            }
        }
    }
}