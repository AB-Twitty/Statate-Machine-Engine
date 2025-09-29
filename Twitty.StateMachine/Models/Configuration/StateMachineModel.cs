namespace Twitty.StateMachine.Models.Configuration
{
    /// <summary>
    /// Represents the configuration model for a state machine, including states and transitions.
    /// </summary>
    public class StateMachineModel
    {
        /// <summary>
        /// Gets or sets the collection of possible states.
        /// </summary>
        public IEnumerable<string> States { get; set; } = [];

        /// <summary>
        /// Gets or sets the collection of transitions.
        /// </summary>
        public IEnumerable<TransitionModel> Transitions { get; set; } = [];
    }
}
