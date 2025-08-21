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
    public sealed record ListUserViewHandler(IRepository Repository) : IRequestHandler<ListUserViewCommand, List<UserViewModel>>
    {
        public async Task<List<UserViewModel>> Handle(ListUserViewCommand command, CancellationToken ct)
        {
            var list = await Repository.Query<UserDTO>()
                .Include(v => v.Vaccinations).Select(v => new UserViewModel
                {
                    Id = v.Id,
                    Name = v.Name,
                    TotalDoses = v.Vaccinations != null ? v.Vaccinations.Count() : 0,
                    LastVaccination = v.Vaccinations != null && v.Vaccinations.Any()
                    ? v.Vaccinations
                        .OrderByDescending(d => d.DateApplied)
                        .Select(u => u.DateApplied)
                        .FirstOrDefault()
                    : (DateTime?)null
                }).ToListAsync();

            
            return list.OrderByDescending(user => user.LastVaccination).ToList();
        }        
    }
}
