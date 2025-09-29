using Twitty.StateMachine.Contracts.Models;
using Twitty.StateMachine.Models;

namespace Twitty.StateMachine.Contracts.Handlers
{
    /// <summary>
    /// Represents a delegate for handling a state transition in a pipeline.
    /// </summary>
    /// <typeparam name="TAggregate">The aggregate type.</typeparam>
    /// <param name="context">The transition context.</param>
    /// <returns>The result of the state transition.</returns>
    public delegate Task<StateTransitionResult<TAggregate>> TransitionHandlerDelegate<TAggregate>(
        TransitionContext<TAggregate> context
    ) where TAggregate : IStateful;
}
