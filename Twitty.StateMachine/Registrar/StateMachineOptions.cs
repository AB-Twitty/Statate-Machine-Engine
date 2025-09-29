using Twitty.StateMachine.Contracts.Builders.Models;

namespace Twitty.StateMachine.Registrar
{
    /// <summary>
    /// Configuration options for setting up a state machine.
    /// </summary>
    public class StateMachineOptions
    {
        /// <summary>
        /// Gets or sets the builder model used to configure the state machine.
        /// </summary>
        public IStateMachineBuilderModel BuilderModel { get; set; }
    }
}