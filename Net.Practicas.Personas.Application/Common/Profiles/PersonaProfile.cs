using AutoMapper;
using Net.Practicas.Personas.Application.Dtos.Personas;
using Net.Practicas.Personas.Domain.Entities;

namespace Net.Practicas.Personas.Application.Common.Profiles
{
    public class PersonaProfile : Profile
    {
        public PersonaProfile()
        {
            CreateMap<RegistrarPersonaDto, PersonaEntity>();
            CreateMap<PersonaEntity, PersonaDto>();
        }
    }
}
