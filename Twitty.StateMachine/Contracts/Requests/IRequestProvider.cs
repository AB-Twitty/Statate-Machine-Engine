using Twitty.StateMachine.Contracts.Models;
using Twitty.StateMachine.Models;

namespace Twitty.StateMachine.Contracts.Requests
{
    /// <summary>
    /// Provides a request object for a state transition based on the transition context.
    /// </summary>
    /// <typeparam name="TAggregate">The aggregate type.</typeparam>
    /// <typeparam name="TRequest">The request type.</typeparam>
    public interface IRequestProvider<TAggregate, TRequest>
        where TAggregate : IStateful
        where TRequest : class
    {
        /// <summary>
        /// Gets the request object for the specified transition context.
        /// </summary>
        /// <param name="context">The transition context.</param>
        /// <returns>The request object.</returns>
        TRequest GetRequest(TransitionContext<TAggregate> context);
    }
}
