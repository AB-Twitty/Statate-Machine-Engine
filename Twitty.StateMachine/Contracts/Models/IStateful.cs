namespace Twitty.StateMachine.Contracts.Models
{
    /// <summary>
    /// Represents an entity that has a state.
    /// </summary>
    public interface IStateful
    {
        /// <summary>
        /// Gets or sets the current state as a string.
        /// </summary>
        string State { get; set; }
    }
}
