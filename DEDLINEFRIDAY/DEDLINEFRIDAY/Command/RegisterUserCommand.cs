using MyMediator.Interfaces;
using MyMediator.Types;

namespace DEDLINEFRIDAY.Command
{
        public class RegisterUserCommand : IRequest<Unit>
        {
            public string? Email { get; set; } = "";
            public string? Password { get; set; } = "";
            public string? FirstName { get; set; } = "";
            public string? LastName { get; set; } = "";
            public DateTime DateOfBirth { get; set; } = new DateTime();
            public string? Phone { get; set; } = "";
            public string? Info { get; set; } = "";

            public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Unit>
            {

            private readonly _29102025bdContext db;
                public RegisterUserCommandHandler(_29102025bdContext db)
                {
                    this.db = db;
                }

                public async Task<Unit> HandleAsync(RegisterUserCommand request, CancellationToken ct = default)
                {
                    db.Users.Add(new User
                    {
                        Email = request.Email,
                        Password = request.Password,
                        FirstName = request.FirstName,
                        LastName = request.LastName,
                        DateOfBirth = request.DateOfBirth,
                        Phone = request.Phone,
                        Info = request.Info
                    });

                    await db.SaveChangesAsync();

                    return Unit.Value;
                }
            }
        }
}