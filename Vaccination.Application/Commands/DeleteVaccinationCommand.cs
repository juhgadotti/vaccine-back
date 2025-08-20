using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vaccination.Application.Commands
{
    public class DeleteVaccinationCommand : IRequest
    {
        public long VaccinationId { get; set; }
    }
}
