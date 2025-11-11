using AutoMapper;
using MediatR;
using Net.Practicas.Personas.Application.Dtos;
using Net.Practicas.Personas.Application.Dtos.Personas;
using Net.Practicas.Personas.Application.Interfaces.Repositories;

namespace Net.Practicas.Personas.Application.Features.Persona.Queries
{
    public class ConsultarPersonaPorIdHandler : IRequestHandler<ConsultarPersonaPorIdQuery, ResponseModelDto>
    {
        private readonly IPersonaRepository _personaRepository;
        private readonly IMapper _mapper;
        public ConsultarPersonaPorIdHandler(IPersonaRepository personaRepository, IMapper mapper)
        {
            _personaRepository = personaRepository;
            _mapper = mapper;
        }
        public async Task<ResponseModelDto> Handle(ConsultarPersonaPorIdQuery request, CancellationToken cancellationToken)
        {
            var personaEntity = await _personaRepository.ConsultarPorIdAsync(request.Id);
            if(personaEntity is not null)
            {
                var personaDto = _mapper.Map<PersonaDto>(personaEntity);
                return new ResponseModelDto(personaDto);
            }

            return new ResponseModelDto("Persona no encontrada con el Id proporcionado.");
        }
    }
}
