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

        
    }
}
