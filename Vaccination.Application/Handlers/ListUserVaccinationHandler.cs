using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vaccination.Application.Commands;
using Vaccination.Domain.Entities;
using Vaccination.Domain.Interfaces;
using Vaccination.Domain.Models;

namespace Vaccination.Application.Handlers
{
    public sealed record ListUserVaccinationHandler(IRepository Repository) : IRequestHandler<ListUserVaccinationCommand, List<UserVaccinationModel>>
    {
        public async Task<List<UserVaccinationModel>> Handle(ListUserVaccinationCommand command, CancellationToken ct)
        {
            var userHistory = await Repository.Query<VaccinationDTO>()
                .Include(v => v.Vaccine) 
                .Where(v => v.UserId == command.UserId)
                .GroupBy(v => v.Vaccine)
                .Select(g => new UserVaccinationModel
                {
                    VaccineId = g.Key.Id,
                    Name = g.Key.Name,
                    TotalDoses = g.Count(),
                    Doses = g.OrderBy(x => x.Dose) 
                        .Select(x => new VaccinationModel
                        {
                            Id = x.Id,
                            VaccineId = x.VaccineId,
                            Dose = x.Dose,
                            DateApplied = x.DateApplied
                        })
                        .ToList()
                }).ToListAsync();

            return userHistory;
        }
    }
}
