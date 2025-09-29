using Twitty.StateMachine.Contracts.Builders.Models;
using Twitty.StateMachine.Enums;

namespace Twitty.StateMachine.Models.Builders
{
    /// <summary>
    /// Represents a builder model for constructing a state machine from configuration.
    /// </summary>
    public class StateMachineFromConfigurationBuilderModel : IStateMachineBuilderModel
    {
        /// <summary>
        /// Gets or sets the configuration section name containing the state machine definition.
        /// </summary>
        public string SectionName { get; set; }

        /// <inheritdoc />
        public BuilderStrategyType BuilderStrategy => BuilderStrategyType.FromConfiguration;
    }
}
