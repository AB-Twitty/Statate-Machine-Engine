using System.Text.Json;
using Twitty.StateMachine.Contracts.Handlers;
using Twitty.StateMachine.Contracts.Models;
using Twitty.StateMachine.Models;

namespace Twitty.StateMachine.Imp.Handlers.Common
{
    public class SendEmailHandler<TAggregate> : ITransitionWithRequestHandler<TAggregate, EmailRequest> where TAggregate : IStateful
    {
        public async Task<StateTransitionResult<TAggregate>> HandleAsync(TransitionContext<TAggregate> transitionContext,
            TransitionHandlerDelegate<TAggregate> next, EmailRequest request)
        {
            Console.WriteLine("In email handler");
            Console.WriteLine($"Sending this email: {JsonSerializer.Serialize(request)}");

            return await next(transitionContext);
        }
    }

    public class EmailRequest
    {
        public string From { get; set; }
        public string To { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
    }
}
