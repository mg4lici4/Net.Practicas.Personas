using MediatR;
using Net.Practicas.Personas.Application.Dtos;
using Net.Practicas.Personas.Application.Dtos.Personas;

namespace Net.Practicas.Personas.Application.Features.Persona.Commands
{
    public class EliminarPersonaPorIdCommand : IRequest<ResponseModelDto>
    {
        public required PersonaIdDto PersonaIdDto { get; set; }
    }
}
