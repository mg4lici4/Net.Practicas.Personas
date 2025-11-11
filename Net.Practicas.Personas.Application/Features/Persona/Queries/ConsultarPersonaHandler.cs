using AutoMapper;
using MediatR;
using Net.Practicas.Personas.Application.Dtos;
using Net.Practicas.Personas.Application.Dtos.Personas;
using Net.Practicas.Personas.Application.Interfaces.Repositories;

namespace Net.Practicas.Personas.Application.Features.Persona.Queries
{
    public class ConsultarPersonaHandler : IRequestHandler<ConsultarPersonaQuery, ResponseModelDto>
    {        
        private readonly IPersonaRepository _personaRepository;
        private readonly IMapper _mapper;
        public ConsultarPersonaHandler(IPersonaRepository personaRepository, IMapper mapper)
        {
            _personaRepository = personaRepository;
            _mapper = mapper;
        }
        public async Task<ResponseModelDto> Handle(ConsultarPersonaQuery request, CancellationToken cancellationToken)
        {
            var personas = await _personaRepository.ConsultarRegistrosAsync();
            var personasDtos = _mapper.Map<IEnumerable<PersonaDto>>(personas);
            return new ResponseModelDto(personasDtos);
        }
    }
}
