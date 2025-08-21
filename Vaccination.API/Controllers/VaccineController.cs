using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using Vaccination.Application.Commands;

namespace Vaccination.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VaccineController(IMediator Mediator) : ControllerBase
    {
        [HttpPost]
        [Route("")]
        public async Task<IActionResult> Register([FromBody] RegisterVaccineCommand request)
        {
            await Mediator.Send(request);
            return Created();
        }

        [HttpGet]
        [Route("")]
        public async Task<IActionResult> List()
        {
            var vaccineList = await Mediator.Send(new ListVaccineCommand());
            return Ok(vaccineList);
        }
    }
}
