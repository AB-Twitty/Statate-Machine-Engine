using Twitty.StateMachine.Contracts.Handlers;
using Twitty.StateMachine.Contracts.Models;
using Twitty.StateMachine.Models;

namespace Twitty.StateMachine.Imp.Handlers.Adapters
{
    /// <summary>
    /// Adapts a non-generic transition handler to a strongly-typed generic handler.
    /// </summary>
    /// <typeparam name="TAggregate">The aggregate type.</typeparam>
    public class NonGenericToGenericHandlerAdapter<TAggregate> : ITransitionHandler<TAggregate>
        where TAggregate : IStateful
    {
        private readonly ITransitionHandler<IStateful> _innerHandler;

        public NonGenericToGenericHandlerAdapter(ITransitionHandler<IStateful> innerHandler)
        {
            _innerHandler = innerHandler;
        }

        /// <inheritdoc />
        public Task<StateTransitionResult<TAggregate>> HandleAsync(TransitionContext<TAggregate> transitionContext,
            TransitionHandlerDelegate<TAggregate> next)
        {
            var adaptedDelegate = TransitionHandlerDelegateAdapter.ToIStateful(next);
            return _innerHandler.HandleAsync(transitionContext, adaptedDelegate)
                .ContinueWith(t => (StateTransitionResult<TAggregate>)t.Result);
        }
    }
}
