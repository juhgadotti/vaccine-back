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

namespace Vaccination.Application.Handlers
{
    public sealed record DeleteUserHandler(IRepository Repository) : IRequestHandler<DeleteUserCommand>
    {
        public async Task Handle(DeleteUserCommand command, CancellationToken ct)
        {
            var user = Repository.Query<UserDTO>().FirstOrDefault(d => d.Id == command.UserId) ?? throw new Exception("Usuário não encontrado");
            await Repository.Delete<UserDTO>(user);
        }
    }
}
