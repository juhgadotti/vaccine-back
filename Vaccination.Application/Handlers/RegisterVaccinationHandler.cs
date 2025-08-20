using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vaccination.Application.Commands;
using Vaccination.Domain.Entities;
using Vaccination.Domain.Interfaces;

namespace Vaccination.Application.Handlers
{
    public sealed record RegisterVaccinationHandler(IRepository Repository) : IRequestHandler<RegisterVaccinationCommand>
    {
        public async Task Handle(RegisterVaccinationCommand command, CancellationToken ct)
        {
            var vaccine = BuildVaccination(command);
            await Repository.Save(vaccine);
        }

        public VaccinationDTO BuildVaccination(RegisterVaccinationCommand command)
        {
            return new VaccinationDTO
            {
                UserId = command.UserId,
                VaccineId = command.VaccineId,
                Dose = command.Dose,
                DateApplied = command.DateApplied
            };
        }        
    }
}
