namespace Twitty.StateMachine.Models.Configuration
{
    /// <summary>
    /// Represents a transition between two states, including the handlers to execute.
    /// </summary>
    public class TransitionModel
    {
        /// <summary>
        /// Gets or sets the source state.
        /// </summary>
        public string From { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the target state.
        /// </summary>
        public string To { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the collection of handler keys for this transition.
        /// </summary>
        public IEnumerable<string> Handlers { get; set; } = [];
    }
}
