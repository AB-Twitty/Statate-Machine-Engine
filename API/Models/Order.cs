using Twitty.StateMachine.Contracts.Models;

namespace API.Models
{
    public class Order : IStateful
    {
        public int Id { get; set; }
        public decimal Total { get; set; }
        public string ShippingArea { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;

        public OrderStatus StateEnum
        {
            get
            {
                return Enum.TryParse(State, true, out OrderStatus val) ? val : default;
            }
            set
            {
                State = value.ToString();
            }
        }
    }

    public enum OrderStatus
    {
        Pending,
        Processing,
        Shipped
    }
}
