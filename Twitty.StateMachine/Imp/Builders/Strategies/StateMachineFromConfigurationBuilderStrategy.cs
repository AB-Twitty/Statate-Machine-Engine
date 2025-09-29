using Microsoft.Extensions.Configuration;
using Twitty.StateMachine.Contracts.Builders.Models;
using Twitty.StateMachine.Contracts.Builders.Strategies;
using Twitty.StateMachine.Models.Builders;
using Twitty.StateMachine.Models.Configuration;

namespace Twitty.StateMachine.Imp.Builders.Strategies
{
    /// <summary>
    /// State machine builder strategy that constructs the model from configuration.
    /// </summary>
    public class StateMachineFromConfigurationBuilderStrategy : IStateMachineBuilderStrategy
    {
        private readonly IConfiguration _configuration;

        public StateMachineFromConfigurationBuilderStrategy(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        /// <inheritdoc />
        public StateMachineModel BuildStateMachineModel(IStateMachineBuilderModel builderModel)
        {
            if (builderModel is not StateMachineFromConfigurationBuilderModel configBuilderModel)
                throw new ArgumentException($"builderModel must be of type {nameof(StateMachineFromConfigurationBuilderModel)}", nameof(builderModel));

            var model = new StateMachineModel();
            _configuration.GetRequiredSection(configBuilderModel.SectionName).Bind(model);
            return model;
        }
    }
}
