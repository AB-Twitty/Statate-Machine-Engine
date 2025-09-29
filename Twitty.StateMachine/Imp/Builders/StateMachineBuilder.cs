using Microsoft.Extensions.DependencyInjection;
using Twitty.StateMachine.Contracts.Builders;
using Twitty.StateMachine.Contracts.Builders.Models;
using Twitty.StateMachine.Contracts.Builders.Strategies;
using Twitty.StateMachine.Contracts.Models;
using Twitty.StateMachine.Contracts.StateMachines;
using Twitty.StateMachine.Imp.StateMachines;
using Twitty.StateMachine.Models.Configuration;

namespace Twitty.StateMachine.Imp.Builders
{
    /// <summary>
    /// Default implementation of <see cref="IStateMachineBuilder"/> that uses strategies to build state machines.
    /// </summary>
    public class StateMachineBuilder : IStateMachineBuilder
    {
        private readonly IServiceProvider _serviceProvider;

        public StateMachineBuilder(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        /// <inheritdoc />
        public IStateMachine<TAggregate> Build<TAggregate>(IStateMachineBuilderModel builderModel)
            where TAggregate : IStateful
        {
            var model = FromBuilderModel(builderModel);
            var transitions = BuildTransitions(model);
            return new StateMachine<TAggregate>(transitions, model.States, _serviceProvider);
        }

        /// <summary>
        /// Builds the transitions dictionary from the state machine model.
        /// </summary>
        /// <param name="model">The state machine model.</param>
        /// <returns>A dictionary mapping transitions to handler keys.</returns>
        protected IDictionary<(string From, string To), IEnumerable<string>> BuildTransitions(StateMachineModel model)
        {
            var transitions = new Dictionary<(string From, string To), IEnumerable<string>>();

            foreach (var transition in model.Transitions)
            {
                transitions.Add((transition.From, transition.To), transition.Handlers);
            }

            return transitions;
        }

        /// <summary>
        /// Builds the <see cref="StateMachineModel"/> from the builder model using the appropriate strategy.
        /// </summary>
        /// <param name="builderModel">The builder model.</param>
        /// <returns>The constructed <see cref="StateMachineModel"/>.</returns>
        protected virtual StateMachineModel FromBuilderModel(IStateMachineBuilderModel builderModel)
        {
            var strategy = _serviceProvider.GetRequiredKeyedService<IStateMachineBuilderStrategy>(builderModel.BuilderStrategy);
            return strategy.BuildStateMachineModel(builderModel);
        }
    }
}
