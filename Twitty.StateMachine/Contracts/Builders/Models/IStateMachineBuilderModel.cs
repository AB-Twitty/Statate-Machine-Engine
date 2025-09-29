using Twitty.StateMachine.Enums;

namespace Twitty.StateMachine.Contracts.Builders.Models
{
    /// <summary>
    /// Represents a model used to configure a state machine builder.
    /// </summary>
    public interface IStateMachineBuilderModel
    {
        /// <summary>
        /// Gets the strategy type used to build the state machine.
        /// </summary>
        BuilderStrategyType BuilderStrategy { get; }
    }
}
