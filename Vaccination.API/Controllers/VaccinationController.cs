using MediatR;
using Microsoft.AspNetCore.Mvc;
using Supabase.Gotrue;
using Vaccination.Application.Commands;

namespace Vaccination.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VaccinationController(IMediator Mediator) : ControllerBase
    {
        [HttpPost]
        [Route("")]
        public async Task<IActionResult> Register([FromBody] RegisterVaccinationCommand request)
        {
            await Mediator.Send(request);
            return Ok();
        }

        [HttpGet]
        [Route("{id:long}")]
        public async Task<IActionResult> List(long id)
        {
            var vaccinationList = await Mediator.Send(new ListUserVaccinationCommand() { UserId = id });

            return Ok(vaccinationList);
        }

        [HttpDelete]
        [Route("{id:long}")]
        public void Delete(long id)
        {
            Mediator.Send(new DeleteVaccinationCommand() { VaccinationId = id });
        }
    }
}
