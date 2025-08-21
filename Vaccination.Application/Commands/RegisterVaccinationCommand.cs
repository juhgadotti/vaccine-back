using MediatR;

namespace Vaccination.Application.Commands
{
    public class RegisterVaccinationCommand : IRequest
    {
        public required long VaccineId { get; set; }
        public required long UserId { get; set; }
        public required int Dose { get; set; }
        public required DateTime DateApplied { get; set; }
    }
}
