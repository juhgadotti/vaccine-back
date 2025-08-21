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
    public sealed record RegisterUserHandler(IRepository Repository) : IRequestHandler<RegisterUserCommand>
    {
        public async Task Handle(RegisterUserCommand command, CancellationToken ct)
        {
            var user = BuildUser(command);
            await Repository.Save(user);
        }

        public UserDTO BuildUser(RegisterUserCommand user)
        {
            return new UserDTO
            {
                Name = user.Name
            };
        }
    }
}