using System.Text.Json;
using Twitty.StateMachine.Contracts.Handlers;
using Twitty.StateMachine.Contracts.Models;
using Twitty.StateMachine.Models;

namespace Twitty.StateMachine.Imp.Handlers
{
    public class PendingToProcessingHandler : ITransitionWithRequestHandler<MyRequest>
    {
        public async Task<StateTransitionResult<IStateful>> HandleAsync(TransitionContext<IStateful> transitionContext,
            TransitionHandlerDelegate<IStateful> next, MyRequest request)
        {
            Console.WriteLine($"The handler name is : {nameof(PendingToProcessingHandler)}");
            Console.WriteLine("This handler handles state change from Pending to Processing");
            Console.WriteLine($"here is the request i got: {JsonSerializer.Serialize(request)}");
            Console.WriteLine($"reading the property name of the request: Name = {request.Name}");

            return await next(transitionContext);
        }
    }

    public class MyRequest { public string Name { get; set; } }
}
