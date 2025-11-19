using MediatR;
using Microsoft.AspNetCore.Mvc;
using Net.Practicas.Personas.Application.Dtos.Personas;
using Net.Practicas.Personas.Application.Features.Persona.Commands;
using Net.Practicas.Personas.Application.Features.Persona.Queries;

namespace Net.Practicas.Personas.Api.Controllers
{
    [ApiController]
    [Route("v1/practicas/[controller]")]
    public class PersonasController : ControllerBase
    {
        private readonly IMediator _mediator;
        public PersonasController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost(Name = "Registrar")]
        public async Task<IActionResult> Registrar(RegistrarPersonaDto registrarPersonaDto)
        {
            var command = new RegistrarPersonaCommand() { RegistrarPersonaDto = registrarPersonaDto };
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpGet(Name = "Consultar")]
        public async Task<IActionResult> Consultar()
        {
            var query = new ConsultarPersonaQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id}", Name = "ConsultarPorId")]
        public async Task<IActionResult> ConsultarPorId(long id)
        {
            var query = new ConsultarPersonaPorIdQuery() { Id = id};
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpDelete(Name = "Eliminar")]
        public async Task<IActionResult> Eliminar(PersonaIdDto personaIdDto)
        {
            var command = new EliminarPersonaPorIdCommand() { PersonaIdDto = personaIdDto };
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
