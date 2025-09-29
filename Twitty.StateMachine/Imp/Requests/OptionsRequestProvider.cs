using Twitty.StateMachine.Contracts.Models;
using Twitty.StateMachine.Contracts.Requests;
using Twitty.StateMachine.Models;
using Twitty.StateMachine.Registrar;

namespace Twitty.StateMachine.Imp.Requests
{
    /// <summary>
    /// Provides a request object for a state transition using configured options.
    /// </summary>
    /// <typeparam name="TAggregate">The aggregate type.</typeparam>
    /// <typeparam name="TRequest">The request type.</typeparam>
    public class OptionsRequestProvider<TAggregate, TRequest> : IRequestProvider<TAggregate, TRequest>
        where TAggregate : IStateful
        where TRequest : class
    {
        private readonly RequestProviderOptions<TAggregate, TRequest> _options;

        public OptionsRequestProvider(RequestProviderOptions<TAggregate, TRequest> options)
        {
            _options = options;
        }

        /// <inheritdoc />
        public TRequest GetRequest(TransitionContext<TAggregate> context)
        {
            if (_options.RequestFactory != null)
                return _options.RequestFactory(context);

            throw new InvalidOperationException("No request factory configured.");
        }
    }
}
