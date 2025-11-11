using AutoMapper;
using Net.Practicas.Personas.Api.Tests.Infrastructure;
using Net.Practicas.Personas.Application.Common.Profiles;
using Net.Practicas.Personas.Application.Dtos.Personas;
using Net.Practicas.Personas.Application.Features.Persona.Queries;
using Net.Practicas.Personas.Infraestructure.Repositories;


namespace Net.Practicas.Personas.Api.Tests.Application.Features.Personas
{
    public class PersonasQueriesTests : BasePruebas
    {
        [Fact]
        public async void BuscarRegistros_ValidarRespuesta()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile(new PersonaProfile()));
            var mapper = config.CreateMapper();

            var personaRepository = new PersonaRepository(ConstruirContextoPersonas());
            var handler = new ConsultarPersonaHandler(personaRepository, mapper);
            var query = new ConsultarPersonaQuery();
            var resultado = await handler.Handle(query, CancellationToken.None);
            Assert.NotNull(resultado);

            var personasDto = (List<PersonaDto>)resultado.Datos;
            Assert.NotNull(personasDto);
        }

        [Theory]
        [InlineData(1, "GANM970417HMCLGC03")]
        public async void BuscarRegistroPorId_ValidarConCurpRegistrado(long id, string curpRegistrado)
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile(new PersonaProfile()));
            var mapper = config.CreateMapper();

            var personaRepository = new PersonaRepository(ConstruirContextoPersonas());
            var handler = new ConsultarPersonaPorIdHandler(personaRepository, mapper);
            var query = new ConsultarPersonaPorIdQuery() { Id = id };
            var resultado = await handler.Handle(query, CancellationToken.None);
            Assert.NotNull(resultado);

            var personaDto = (PersonaDto)resultado.Datos;
            Assert.Equal(personaDto.Curp, curpRegistrado);
        }
    }
}
