using Twitty.StateMachine.Contracts.Models;
using Twitty.StateMachine.Models;

namespace Twitty.StateMachine.Contracts.StateMachines
{
    /// <summary>
    /// Represents a state machine for a specific aggregate type.
    /// </summary>
    /// <typeparam name="TAggregate">The aggregate type that implements <see cref="IStateful"/>.</typeparam>
    public interface IStateMachine<TAggregate> where TAggregate : IStateful
    {
        /// <summary>
        /// Gets the collection of all possible states for this state machine.
        /// </summary>
        IEnumerable<string> States { get; }

        /// <summary>
        /// Gets the dictionary of allowed transitions and their associated handler keys.
        /// </summary>
        IDictionary<(string From, string To), IEnumerable<string>> Transitions { get; }

        /// <summary>
        /// Executes a transition for the specified aggregate to the given state.
        /// </summary>
        /// <param name="aggregate">The aggregate instance to transition.</param>
        /// <param name="toState">The target state.</param>
        /// <param name="requests">Optional dictionary of request data for handlers.</param>
        /// <returns>A <see cref="StateTransitionResult{TAggregate}"/> representing the outcome.</returns>
        Task<StateTransitionResult<TAggregate>> TransitionAsync(
            TAggregate aggregate,
            string toState,
            IDictionary<string, object>? requests = null);

        /// <summary>
        /// Gets the collection of allowed target states for the specified current state.
        /// </summary>
        /// <param name="currentState">The current state.</param>
        /// <returns>A collection of allowed target states.</returns>
        IEnumerable<string> GetAllowedTransitions(string currentState);
    }
}
