using Twitty.StateMachine.Contracts.Builders.Models;
using Twitty.StateMachine.Models.Configuration;

namespace Twitty.StateMachine.Contracts.Builders.Strategies
{
    /// <summary>
    /// Defines a strategy for building a <see cref="StateMachineModel"/> from a builder model.
    /// </summary>
    public interface IStateMachineBuilderStrategy
    {
        /// <summary>
        /// Builds a <see cref="StateMachineModel"/> from the specified builder model.
        /// </summary>
        /// <param name="builderModel">The builder model containing configuration data.</param>
        /// <returns>A <see cref="StateMachineModel"/> instance.</returns>
        StateMachineModel BuildStateMachineModel(IStateMachineBuilderModel builderModel);
    }
}
