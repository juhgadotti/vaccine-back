using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vaccination.Domain.Models;

namespace Vaccination.Application.Commands
{
    public class ListUserVaccinationCommand : IRequest<List<UserVaccinationModel>>
    {
        public long UserId { get; set; }
    }
}
