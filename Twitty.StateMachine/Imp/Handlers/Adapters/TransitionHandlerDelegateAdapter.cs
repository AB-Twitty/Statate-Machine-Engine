using Twitty.StateMachine.Contracts.Handlers;
using Twitty.StateMachine.Contracts.Models;
using Twitty.StateMachine.Models;

namespace Twitty.StateMachine.Imp.Handlers.Adapters
{
    /// <summary>
    /// Provides helper methods to adapt transition handler delegates between generic and non-generic forms.
    /// </summary>
    public static class TransitionHandlerDelegateAdapter
    {
        /// <summary>
        /// Adapts a strongly-typed transition handler delegate to a non-generic delegate.
        /// </summary>
        /// <typeparam name="TAggregate">The aggregate type.</typeparam>
        /// <param name="handler">The strongly-typed handler delegate.</param>
        /// <returns>A non-generic handler delegate.</returns>
        public static TransitionHandlerDelegate<IStateful> ToIStateful<TAggregate>(TransitionHandlerDelegate<TAggregate> handler)
            where TAggregate : IStateful
        {
            return ctx =>
            {
                var typedCtx = (TransitionContext<TAggregate>)ctx;
                return handler(typedCtx).ContinueWith(t => (StateTransitionResult<IStateful>)t.Result);
            };
        }

        /// <summary>
        /// Adapts a non-generic transition handler delegate to a strongly-typed delegate.
        /// </summary>
        /// <typeparam name="TAggregate">The aggregate type.</typeparam>
        /// <param name="handler">The non-generic handler delegate.</param>
        /// <returns>A strongly-typed handler delegate.</returns>
        public static TransitionHandlerDelegate<TAggregate> FromIStateful<TAggregate>(TransitionHandlerDelegate<IStateful> handler)
            where TAggregate : IStateful
        {
            return ctx =>
            {
                TransitionContext<IStateful> baseCtx = ctx;
                return handler(baseCtx).ContinueWith(t => (StateTransitionResult<TAggregate>)t.Result);
            };
        }
    }
}
