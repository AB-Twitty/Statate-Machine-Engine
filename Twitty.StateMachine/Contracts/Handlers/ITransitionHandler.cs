using Twitty.StateMachine.Contracts.Models;
using Twitty.StateMachine.Models;

namespace Twitty.StateMachine.Contracts.Handlers
{
    /// <summary>
    /// Defines a strongly-typed handler for a state transition for a specific aggregate type.
    /// </summary>
    /// <typeparam name="TAggregate">The aggregate type.</typeparam>
    public interface ITransitionHandler<TAggregate>
        where TAggregate : IStateful
    {
        /// <summary>
        /// Handles the state transition for the specified aggregate.
        /// </summary>
        /// <param name="transitionContext">The transition context.</param>
        /// <param name="next">The next handler in the pipeline.</param>
        /// <returns>The result of the state transition.</returns>
        Task<StateTransitionResult<TAggregate>> HandleAsync(
            TransitionContext<TAggregate> transitionContext,
            TransitionHandlerDelegate<TAggregate> next);
    }

    /// <summary>
    /// Defines a non-generic handler for a state transition.
    /// </summary>
    public interface ITransitionHandler : ITransitionHandler<IStateful>
    {
    }
}
