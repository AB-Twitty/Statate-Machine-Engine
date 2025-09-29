using Twitty.StateMachine.Contracts.Models;
using Twitty.StateMachine.Models;

namespace Twitty.StateMachine.Registrar
{
    /// <summary>
    /// Represents options for configuring a request provider for a state transition.
    /// </summary>
    /// <typeparam name="TAggregate">The aggregate type.</typeparam>
    /// <typeparam name="TRequest">The request type.</typeparam>
    public class RequestProviderOptions<TAggregate, TRequest>
        where TAggregate : IStateful
        where TRequest : class
    {
        /// <summary>
        /// Gets or sets the factory function to create a request object from the transition context.
        /// </summary>
        public Func<TransitionContext<TAggregate>, TRequest>? RequestFactory { get; set; }
    }
}
