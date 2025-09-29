using Twitty.StateMachine.Contracts.Models;

namespace Twitty.StateMachine.Models
{
    /// <summary>
    /// Represents the context for a state transition.
    /// </summary>
    /// <typeparam name="TAggregate">The aggregate type.</typeparam>
    public class TransitionContext<TAggregate> where TAggregate : IStateful
    {
        /// <summary>
        /// Gets the aggregate instance being transitioned.
        /// </summary>
        public TAggregate Aggregate { get; }

        /// <summary>
        /// Gets the source state.
        /// </summary>
        public string FromState { get; }

        /// <summary>
        /// Gets the target state.
        /// </summary>
        public string ToState { get; }

        /// <summary>
        /// Gets the dictionary of requests or additional data for the transition.
        /// </summary>
        public IDictionary<string, object> Requests { get; }

        public TransitionContext(TAggregate aggregate, string fromState, string toState, IDictionary<string, object> requests)
        {
            Aggregate = aggregate;
            FromState = fromState;
            ToState = toState;
            Requests = requests;
        }

        /// <summary>
        /// Implicitly converts a <see cref="TransitionContext{TAggregate}"/> to a <see cref="TransitionContext{IStateful}"/>.
        /// </summary>
        public static implicit operator TransitionContext<IStateful>(TransitionContext<TAggregate> context)
            => new TransitionContext<IStateful>(context.Aggregate, context.FromState, context.ToState, context.Requests);

        /// <summary>
        /// Explicitly converts a <see cref="TransitionContext{IStateful}"/> to a <see cref="TransitionContext{TAggregate}"/>.
        /// </summary>
        public static explicit operator TransitionContext<TAggregate>(TransitionContext<IStateful> context)
            => new TransitionContext<TAggregate>((TAggregate)context.Aggregate, context.FromState, context.ToState, context.Requests);
    }
}
