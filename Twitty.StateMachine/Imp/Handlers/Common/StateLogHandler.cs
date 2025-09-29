using System.Text.Json;
using Twitty.StateMachine.Contracts.Handlers;
using Twitty.StateMachine.Contracts.Models;
using Twitty.StateMachine.Models;

namespace Twitty.StateMachine.Imp.Handlers.Common
{
    public class StateLogHandler : ITransitionHandler
    {
        public async Task<StateTransitionResult<IStateful>> HandleAsync(TransitionContext<IStateful> transitionContext,
            TransitionHandlerDelegate<IStateful> next)
        {
            Console.WriteLine("This is the logging handler");
            Console.WriteLine("Logging the state transition:");
            Console.WriteLine(JsonSerializer.Serialize(transitionContext));
            Console.WriteLine("==================================");

            return await next(transitionContext);
        }
    }
}
