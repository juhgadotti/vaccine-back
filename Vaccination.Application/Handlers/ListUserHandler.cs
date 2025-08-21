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
    public class ListUserHandler(IRepository Repository) : IRequestHandler<ListUserCommand, List<UserModel>>
    {
        public async Task<List<UserModel>> Handle(ListUserCommand request, CancellationToken cancellationToken)
        {
            var userList = await Repository.Query<UserDTO>().ToListAsync();
            return BuildUserList(userList);
        }

        public List<UserModel> BuildUserList(List<UserDTO> userList)
        {
            return userList.Select(dto => new UserModel()
            {
                Id = dto.Id,
                Name = dto.Name
            }).ToList();
        }
    }
}