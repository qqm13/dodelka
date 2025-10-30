using MyMediator.Interfaces;
using MyMediator.Types;

namespace DEDLINEFRIDAY.Command
{
    public class CreateOrderCommand : IRequest<Unit>
    {
        public int UserId { get; set; } = 1;
        public int ProductId { get; set; } = 1;
        public int ProductCount { get; set; } = 1;
        public string PaymentMethod { get; set; } = "";
        public string House { get; set; } = "";
        public string Street { get; set; } = ""; 
        public string City { get; set; } = "";
        public int PostalCode { get; set; } = 1;

        public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Unit>
        {

            private readonly _29102025bdContext db;
            public CreateOrderCommandHandler(_29102025bdContext db)
            {
                this.db = db;
            }

            public async Task<Unit> HandleAsync(CreateOrderCommand request, CancellationToken ct = default)
            {
                Order order = new Order {
                    City = request.City,
                    House = request.House,
                    Street = request.Street,
                    PaymentMethod = request.PaymentMethod,
                    PostalCode = request.PostalCode,
                    Userid = request.UserId };
                db.Orders.Add(order); 
                await db.SaveChangesAsync();
                var orderId = order.Id;

                db.Items.Add(new Item
                {
                    Count = request.ProductCount,
                    Productid = request.ProductId,
                    Orderid = orderId,
                });
                await db.SaveChangesAsync();
                return Unit.Value;
            }
        }
    }
}