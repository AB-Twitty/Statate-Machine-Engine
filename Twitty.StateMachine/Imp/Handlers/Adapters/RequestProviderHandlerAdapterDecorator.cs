using Twitty.StateMachine.Contracts.Handlers;
using Twitty.StateMachine.Contracts.Models;
using Twitty.StateMachine.Contracts.Requests;
using Twitty.StateMachine.Models;

namespace Twitty.StateMachine.Imp.Handlers.Adapters
{
    /// <summary>
    /// Decorates a transition handler with a request provider.
    /// </summary>
    /// <typeparam name="TAggregate">The aggregate type.</typeparam>
    /// <typeparam name="TRequest">The request type.</typeparam>
    public class RequestProviderHandlerAdapterDecorator<TAggregate, TRequest> : ITransitionHandler<TAggregate>
        where TAggregate : IStateful
        where TRequest : class
    {
        private readonly ITransitionWithRequestHandler<TAggregate, TRequest> _innerHandler;
        private readonly IRequestProvider<TAggregate, TRequest> _requestProvider;

        public RequestProviderHandlerAdapterDecorator(ITransitionWithRequestHandler<TAggregate, TRequest> innerHandler,
            IRequestProvider<TAggregate, TRequest> requestProvider)
        {
            _innerHandler = innerHandler;
            _requestProvider = requestProvider;
        }

        /// <inheritdoc />
        public Task<StateTransitionResult<TAggregate>> HandleAsync(TransitionContext<TAggregate> transitionContext,
            TransitionHandlerDelegate<TAggregate> next)
        {
            var handlerRequest = _requestProvider.GetRequest(transitionContext);
            return _innerHandler.HandleAsync(transitionContext, next, handlerRequest);
        }
    }
}