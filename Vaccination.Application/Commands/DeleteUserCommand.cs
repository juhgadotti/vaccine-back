using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vaccination.Application.Commands
{
    public class DeleteUserCommand : IRequest 
    {
        public long UserId { get; set; }
    }
}
