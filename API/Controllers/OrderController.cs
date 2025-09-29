using API.Models;
using Microsoft.AspNetCore.Mvc;
using Twitty.StateMachine.Contracts.StateMachines;
using Twitty.StateMachine.Imp.Handlers;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IStateMachine<Order> _orderStateMachine;
        private readonly IStateMachine<Payment> _paymentStateMachine;

        public OrderController(IStateMachine<Order> orderStateMachine, IStateMachine<Payment> paymentStateMachine)
        {
            _orderStateMachine = orderStateMachine;
            _paymentStateMachine = paymentStateMachine;
        }

        [HttpGet]
        public async Task<IActionResult> Test()
        {
            var order = new Order
            {
                Id = 1,
                Total = 10m,
                ShippingArea = "Giza",
                State = "pending"
            };

            var toState = "processing";

            var result = await _orderStateMachine.TransitionAsync(order, toState, new Dictionary<string, object>
            {
                ["pendingReq"] = new MyRequest { Name = "This is the pending request name" }
            });

            return Ok(new { Result = result, Order = order });
        }

        [HttpGet("/pay")]
        public async Task<IActionResult> Pay()
        {
            var payment = new Payment
            {
                CustomerName = "Ahmed Ali",
                State = "processing"
            };

            var toState = "shipped";

            var result = await _paymentStateMachine.TransitionAsync(payment, toState, new Dictionary<string, object>
            {
                ["pendingReq"] = new MyRequest { Name = "This is the pending request for payment" }
            });

            return Ok(new { Result = result, Payment = payment });
        }
    }
}
