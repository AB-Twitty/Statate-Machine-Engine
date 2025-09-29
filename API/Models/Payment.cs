using Twitty.StateMachine.Contracts.Handlers;
using Twitty.StateMachine.Contracts.Models;
using Twitty.StateMachine.Models;

namespace API.Models
{
    public class Payment : IStateful
    {
        public string CustomerName { get; set; }
        public string State { get; set; }
    }

    public class PaymentHandler : ITransitionHandler<Payment>
    {
        public Task<StateTransitionResult<Payment>> HandleAsync(TransitionContext<Payment> transitionContext,
            TransitionHandlerDelegate<Payment> next)
        {
            Console.WriteLine($"Handling payment transition from {transitionContext.FromState} to {transitionContext.ToState} for customer {transitionContext.Aggregate.CustomerName}");

            return next(transitionContext);
        }
    }
}
