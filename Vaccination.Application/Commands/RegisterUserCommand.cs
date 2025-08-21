using MediatR;

namespace Vaccination.Application.Commands
{
    public class RegisterUserCommand : IRequest
    {
        public required string Name { get; set; }
    }
}
