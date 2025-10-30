using DEDLINEFRIDAY.Command;
using Microsoft.AspNetCore.Mvc;
using MyMediator.Types;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace DEDLINEFRIDAY.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CreateController : ControllerBase
    {
        private readonly Mediator mediator;
        public CreateController(MyMediator.Types.Mediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpPost("CreateOrder")]
        public async Task<ActionResult> CreateOrder(int userId, int productId, int count, string paymentMethod, string house, string street, string city, int postalCode)
        {
           
            var command = new CreateOrderCommand { City = city, House = house, PaymentMethod = paymentMethod, PostalCode = postalCode, ProductCount = count, ProductId = productId, Street = street, UserId = userId };
            var result = await mediator.SendAsync(command);
            return Ok();
        }
    }
}
