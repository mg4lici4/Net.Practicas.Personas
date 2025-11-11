using AutoMapper;
using Net.Practicas.Personas.Api.Tests.Infrastructure;
using Net.Practicas.Personas.Application.Common.Profiles;
using Net.Practicas.Personas.Application.Dtos.Personas;
using Net.Practicas.Personas.Application.Features.Persona.Commands;
using Net.Practicas.Personas.Domain.Exceptions;
using Net.Practicas.Personas.Infraestructure.Repositories;

namespace Net.Practicas.Personas.Api.Tests.Application.Features.Personas
{
    public class PersonasCommandsTest : BasePruebas
    {
        [Fact]
        public async void InsertarRegistroPersona_EsperandoSuClave()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile(new PersonaProfile()));
            var mapper = config.CreateMapper();

            var personaRepository = new PersonaRepository(ConstruirContextoPersonas());
            var handler = new RegistrarPersonaHandler(personaRepository, mapper);
            var command = new RegistrarPersonaCommand() 
            { 
                RegistrarPersonaDto = new RegistrarPersonaDto()
                {
                    ApellidoMaterno = "Negrete",
                    ApellidoPaterno = "Galicia",
                    Celular = "5575457651",
                    Curp = "GANM970417HMCLGC13",
                    Email = "mgalicianegrete@gmail.com",
                    FechaNacimiento = "17/04/1997",
                    Nombre = "Macario"
                }
            };

            await Assert.ThrowsAsync<CurpNotUniqueException>(async () => await handler.Handle(command, CancellationToken.None));
        }
    }
}
