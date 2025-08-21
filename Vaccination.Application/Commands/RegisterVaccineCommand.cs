using MediatR;

namespace Vaccination.Application.Commands
{
    public class RegisterVaccineCommand : IRequest
    {
        public required string Name { get; set; }
        public required int Doses { get; set; }
    }
}
