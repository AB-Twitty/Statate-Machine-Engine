using Twitty.StateMachine.Contracts.Builders.Models;
using Twitty.StateMachine.Contracts.Models;
using Twitty.StateMachine.Contracts.StateMachines;

namespace Twitty.StateMachine.Contracts.Builders
{
    /// <summary>
    /// Defines a builder for constructing state machine instances.
    /// </summary>
    public interface IStateMachineBuilder
    {
        /// <summary>
        /// Builds a state machine for the specified aggregate type using the provided builder model.
        /// </summary>
        /// <typeparam name="TAggregate">The aggregate type.</typeparam>
        /// <param name="builderModel">The builder model containing configuration data.</param>
        /// <returns>An <see cref="IStateMachine{TAggregate}"/> instance.</returns>
        IStateMachine<TAggregate> Build<TAggregate>(IStateMachineBuilderModel builderModel)
            where TAggregate : IStateful;
    }
}
