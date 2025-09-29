using Twitty.StateMachine.Contracts.Models;
using Twitty.StateMachine.Models;

namespace Twitty.StateMachine.Contracts.Handlers
{
    /// <summary>
    /// Defines a handler for a state transition that requires a request object.
    /// </summary>
    /// <typeparam name="TAggregate">The aggregate type.</typeparam>
    /// <typeparam name="TRequest">The request type.</typeparam>
    public interface ITransitionWithRequestHandler<TAggregate, TRequest>
        where TAggregate : IStateful
        where TRequest : class
    {
        /// <summary>
        /// Handles the state transition for the specified aggregate and request.
        /// </summary>
        /// <param name="transitionContext">The transition context.</param>
        /// <param name="next">The next handler in the pipeline.</param>
        /// <param name="request">The request object for the transition.</param>
        /// <returns>The result of the state transition.</returns>
        Task<StateTransitionResult<TAggregate>> HandleAsync(
            TransitionContext<TAggregate> transitionContext,
            TransitionHandlerDelegate<TAggregate> next,
            TRequest request);
    }

    /// <summary>
    /// Defines a handler for a state transition that requires a request object, for any aggregate.
    /// </summary>
    /// <typeparam name="TRequest">The request type.</typeparam>
    public interface ITransitionWithRequestHandler<TRequest> : ITransitionWithRequestHandler<IStateful, TRequest>
        where TRequest : class
    {
    }
}
