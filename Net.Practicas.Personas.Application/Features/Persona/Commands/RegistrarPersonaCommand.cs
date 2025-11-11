using MediatR;
using Net.Practicas.Personas.Application.Dtos;
using Net.Practicas.Personas.Application.Dtos.Personas;

namespace Net.Practicas.Personas.Application.Features.Persona.Commands
{
    public class RegistrarPersonaCommand : IRequest<ResponseModelDto>
    {
        public required RegistrarPersonaDto RegistrarPersonaDto { get; set; }
    }
}
