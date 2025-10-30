using DEDLINEFRIDAY.Command;
using Microsoft.AspNetCore.Mvc;
using MyMediator.Types;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace DEDLINEFRIDAY.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RegisterController : ControllerBase
    {
        private readonly Mediator mediator;
        public RegisterController(MyMediator.Types.Mediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpPost("RegisterUser")]
        public async Task<ActionResult> RegisterUser(string email, string password, string firstName, string lastName, DateTime dateOfBerth, string phone, string info)
        {
            var command = new RegisterUserCommand { Email = email, Password = password, FirstName = firstName, LastName = lastName, DateOfBirth = dateOfBerth, Info = info, Phone = phone };
            var result = await mediator.SendAsync(command);
            return Ok();
        }
    }
}
