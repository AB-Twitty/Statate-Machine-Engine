using Microsoft.Extensions.DependencyInjection;
using Twitty.StateMachine.Contracts.Handlers;
using Twitty.StateMachine.Contracts.Models;
using Twitty.StateMachine.Contracts.StateMachines;
using Twitty.StateMachine.Imp.Handlers.Adapters;
using Twitty.StateMachine.Models;

namespace Twitty.StateMachine.Imp.StateMachines
{
    /// <summary>
    /// Represents a state machine for a specific aggregate type.
    /// </summary>
    /// <typeparam name="TAggregate">The aggregate type that implements <see cref="IStateful"/>.</typeparam>
    public class StateMachine<TAggregate> : IStateMachine<TAggregate>
        where TAggregate : IStateful
    {
        private readonly IServiceProvider _serviceProvider;

        public StateMachine(IDictionary<(string From, string To), IEnumerable<string>> transitions,
            IEnumerable<string> states,
            IServiceProvider serviceProvider)
        {
            Transitions = transitions;
            States = states;

            _serviceProvider = serviceProvider;
        }

        /// <inheritdoc/>
        public IDictionary<(string From, string To), IEnumerable<string>> Transitions { get; }

        /// <inheritdoc/>
        public IEnumerable<string> States { get; }

        /// <inheritdoc/>
        public IEnumerable<string> GetAllowedTransitions(string currentState)
        {
            return Transitions.Keys
                .Where(k => k.From == currentState)
                .Select(k => k.To);
        }

        /// <inheritdoc/>
        public async Task<StateTransitionResult<TAggregate>> TransitionAsync(
            TAggregate aggregate,
            string toState,
            IDictionary<string, object>? requests = null)
        {
            var fromState = aggregate.State;

            if (!Transitions.TryGetValue((fromState, toState), out var handlerKeys))
            {
                return new StateTransitionResult<TAggregate>
                (
                    isValid: false,
                    errorMessage: $"Transition from '{fromState}' to '{toState}' is not allowed.",
                    fromState: fromState,
                    toState: toState,
                    updatedAggregate: aggregate
                );
            }

            var context = new TransitionContext<TAggregate>(aggregate, fromState, toState, requests ?? new Dictionary<string, object>());
            TransitionHandlerDelegate<TAggregate> lastHandler = ctx =>
            {
                aggregate.State = toState;
                return Task.FromResult(new StateTransitionResult<TAggregate>
                (
                    isValid: true,
                    errorMessage: "",
                    fromState: ctx.FromState,
                    toState: ctx.ToState,
                    updatedAggregate: aggregate
                ));
            };

            foreach (var handler in BuildHandlersPipeline(handlerKeys))
            {
                var next = lastHandler;
                lastHandler = ctx => handler.HandleAsync(ctx, next);
            }

            return await lastHandler(context);
        }

        /// <summary>
        /// Builds the pipeline of transition handlers based on the provided handler keys.
        /// </summary>
        /// <param name="handlerKeys">A collection of handler keys.</param>
        /// <returns>An enumerable of transition handlers.</returns>
        private IEnumerable<ITransitionHandler<TAggregate>> BuildHandlersPipeline(IEnumerable<string> handlerKeys)
        {
            var pipeline = new List<ITransitionHandler<TAggregate>>();

            foreach (var handlerKey in handlerKeys.Reverse())
            {
                // resolve strong typed handler first
                var handler = _serviceProvider.GetKeyedService<ITransitionHandler<TAggregate>>(handlerKey);
                if (handler != null)
                {
                    pipeline.Add(handler);
                    continue;
                }

                // fallback to non-generic handler
                var nonGenericHandler = _serviceProvider.GetKeyedService<ITransitionHandler<IStateful>>(handlerKey);
                if (nonGenericHandler != null)
                {
                    pipeline.Add(new NonGenericToGenericHandlerAdapter<TAggregate>(nonGenericHandler));
                    continue;
                }

                throw new InvalidOperationException($"Handler '{handlerKey}' not found for aggregate type '{typeof(TAggregate).Name}'.");
            }

            return pipeline;
        }
    }
}
