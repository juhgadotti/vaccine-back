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
    public sealed record RegisterVaccineHandler(IRepository Repository) : IRequestHandler<RegisterVaccineCommand>
    {
        public async Task Handle(RegisterVaccineCommand command, CancellationToken ct)
        {
            var vaccine = BuildVaccine(command);
            await Repository.Save(vaccine);
        }

        public VaccineDTO BuildVaccine(RegisterVaccineCommand command)
        {
            return new VaccineDTO
            {
                Name = command.Name,
                Doses = command.Doses
            };
        }
    }
}
