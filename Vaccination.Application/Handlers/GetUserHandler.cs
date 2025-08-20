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
    public sealed record GetUserHandler(IRepository Repository) : IRequestHandler<GetUserCommand, UserModel>
    {
        public async Task<UserModel> Handle(GetUserCommand request, CancellationToken cancellationToken)
        {
            var user = await Repository.Query<UserDTO>().Include(u => u.Vaccinations).FirstOrDefaultAsync(u => u.Id == request.UserId) ?? throw new Exception("User not found");
            return BuildUserModel(user);
        }

        public UserModel BuildUserModel(UserDTO dto)
        {
            return new UserModel()
            {
                Id = dto.Id,
                Name = dto.Name,
                Vaccinations = dto.Vaccinations?.Select(v => new VaccinationModel
                {
                    Id = v.Id,
                    VaccineId = v.VaccineId,
                    Dose = v.Dose,
                    DateApplied = v.DateApplied,
                   
                }).ToList() ?? new List<VaccinationModel>()
            };
        }
    }
}
