using AutoMapper;
using MediatR;
using Net.Practicas.Personas.Application.Dtos;
using Net.Practicas.Personas.Application.Interfaces.Repositories;
using Net.Practicas.Personas.Domain.Entities;

namespace Net.Practicas.Personas.Application.Features.Persona.Commands
{
    public class RegistrarPersonaHandler : IRequestHandler<RegistrarPersonaCommand, ResponseModelDto>
    {        
        private readonly IPersonaRepository _personaRepository;
        private readonly IMapper _mapper;
        public RegistrarPersonaHandler(IPersonaRepository personaRepository, IMapper mapper)
        {
            _personaRepository = personaRepository;
            _mapper = mapper;
        }
        public async Task<ResponseModelDto> Handle(RegistrarPersonaCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<PersonaEntity>(request.RegistrarPersonaDto);
            var entidadGuarda = await _personaRepository.RegistroAsync(entity);
            return new ResponseModelDto(entidadGuarda.Id);            
        }
    }
}
