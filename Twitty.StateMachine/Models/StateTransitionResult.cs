using Twitty.StateMachine.Contracts.Models;

namespace Twitty.StateMachine.Models
{
    /// <summary>
    /// Represents the result of a state transition.
    /// </summary>
    /// <typeparam name="TAggregate">The aggregate type.</typeparam>
    public class StateTransitionResult<TAggregate> where TAggregate : IStateful
    {
        /// <summary>
        /// Gets or sets a value indicating whether the transition was valid.
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        /// Gets or sets the error message if the transition failed.
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Gets or sets the source state.
        /// </summary>
        public string FromState { get; set; }

        /// <summary>
        /// Gets or sets the target state.
        /// </summary>
        public string ToState { get; set; }

        /// <summary>
        /// Gets or sets the updated aggregate after the transition.
        /// </summary>
        public TAggregate UpdatedAggregate { get; set; }

        public StateTransitionResult(bool isValid, string errorMessage, string fromState, string toState, TAggregate updatedAggregate)
        {
            IsValid = isValid;
            ErrorMessage = errorMessage;
            FromState = fromState;
            ToState = toState;
            UpdatedAggregate = updatedAggregate;
        }

        /// <summary>
        /// Implicitly converts a <see cref="StateTransitionResult{TAggregate}"/> to a <see cref="StateTransitionResult{IStateful}"/>.
        /// </summary>
        public static implicit operator StateTransitionResult<IStateful>(StateTransitionResult<TAggregate> result)
            => new StateTransitionResult<IStateful>(result.IsValid, result.ErrorMessage, result.FromState, result.ToState, result.UpdatedAggregate);

        /// <summary>
        /// Explicitly converts a <see cref="StateTransitionResult{IStateful}"/> to a <see cref="StateTransitionResult{TAggregate}"/>.
        /// </summary>
        public static explicit operator StateTransitionResult<TAggregate>(StateTransitionResult<IStateful> result)
            => new StateTransitionResult<TAggregate>(result.IsValid, result.ErrorMessage, result.FromState, result.ToState, (TAggregate)result.UpdatedAggregate);
    }
}
