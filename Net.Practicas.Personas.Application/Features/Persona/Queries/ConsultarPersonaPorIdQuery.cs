using MediatR;
using Net.Practicas.Personas.Application.Dtos;

namespace Net.Practicas.Personas.Application.Features.Persona.Queries
{
    public class ConsultarPersonaPorIdQuery : IRequest<ResponseModelDto>
    {
        public long Id { get; set; } 
    }
}
