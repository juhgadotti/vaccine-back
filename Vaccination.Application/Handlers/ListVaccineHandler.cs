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
    public sealed record ListVaccineHandler(IRepository Repository) : IRequestHandler<ListVaccineCommand, List<VaccineModel>>
    {
        public async Task<List<VaccineModel>> Handle(ListVaccineCommand command, CancellationToken ct)
        {
            var list = await Repository.Query<VaccineDTO>().ToListAsync();
            return BuildUserModel(list);
        }

        public List<VaccineModel> BuildUserModel(List<VaccineDTO> vaccinationList)
        {
            return vaccinationList.Select(dto => new VaccineModel()
            {
                Id = dto.Id,
                Name = dto.Name,
                Doses = dto.Doses
            }).ToList();
        }
    }
}
