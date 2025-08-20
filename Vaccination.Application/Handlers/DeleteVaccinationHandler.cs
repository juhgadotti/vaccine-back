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
    public sealed record DeleteVaccinationHandler(IRepository Repository) : IRequestHandler<DeleteVaccinationCommand>
    {
        public async Task Handle(DeleteVaccinationCommand request, CancellationToken cancellationToken)
        {
            var vaccination = Repository.Query<VaccinationDTO>().Where(m => m.Id == request.VaccinationId)?.FirstOrDefault();
            await Repository.Delete(vaccination);
        }
    }
}
