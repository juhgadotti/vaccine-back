using MediatR;
using Microsoft.AspNetCore.Mvc;
using Supabase.Gotrue;
using Vaccination.Application.Commands;
using Vaccination.Domain.Models;

namespace Vaccination.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController(IMediator Mediator) : ControllerBase
    {

        [HttpPost]
        [Route("")]
        public async Task<IActionResult> Register([FromBody] RegisterUserCommand request)
        {
            await Mediator.Send(request);
            return Ok();
        }


        [HttpGet]
        [Route("")]
        public async Task<IActionResult> List()
        {
            var userList = await Mediator.Send(new ListUserCommand());
            return Ok(userList);
        }


    }
}
