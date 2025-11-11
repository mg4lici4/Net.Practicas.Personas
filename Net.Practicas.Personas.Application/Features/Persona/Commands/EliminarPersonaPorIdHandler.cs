using MediatR;
using Net.Practicas.Personas.Application.Dtos;
using Net.Practicas.Personas.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Net.Practicas.Personas.Application.Features.Persona.Commands
{
    public class EliminarPersonaPorIdHandler : IRequestHandler<EliminarPersonaPorIdCommand, ResponseModelDto>
    {
        private readonly IPersonaRepository _personaRepository;

        public EliminarPersonaPorIdHandler(IPersonaRepository personaRepository)
        {
            _personaRepository = personaRepository;
        }
        public async Task<ResponseModelDto> Handle(EliminarPersonaPorIdCommand request, CancellationToken cancellationToken)
        {
            var personaEntity = await _personaRepository.ConsultarPorIdAsync(request.PersonaIdDto.Id);
            if(personaEntity is not null)
            {
                var resultado = _personaRepository.EliminarRegistroAsync(personaEntity);
                return new ResponseModelDto();
            }

            return new ResponseModelDto("Persona no encontrada con el Id proporcionado.");
        }
    }
}
