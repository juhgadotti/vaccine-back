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
        [Route("{id:long}")]
        public async Task<IActionResult> GetUser(long id)
        {
            var user = await Mediator.Send(new GetUserCommand { UserId = id });
            return Ok(user);
        }

        [HttpGet]
        [Route("")]
        public async Task<IActionResult> List()
        {
            var userList = await Mediator.Send(new ListUserCommand());
            return Ok(userList);
        }

        [HttpGet]
        [Route("list")]
        public async Task<IActionResult> ListUserView()
        {
            var userList = await Mediator.Send(new ListUserViewCommand());
            return Ok(userList);
        }

        [HttpDelete]
        [Route("{userId:long}")]
        public void Delete(long userId)
        {
            Mediator.Send(new DeleteUserCommand { UserId = userId });
        }
    }
}
