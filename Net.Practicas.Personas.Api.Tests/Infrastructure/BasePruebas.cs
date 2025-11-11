using Microsoft.EntityFrameworkCore;
using Net.Practicas.Personas.Infraestructure.Persistence;

namespace Net.Practicas.Personas.Api.Tests.Infrastructure
{
    public class BasePruebas
    {
        protected static PersonaDBContext ConstruirContextoPersonas()
        {
            var opciones = new DbContextOptionsBuilder<PersonaDBContext>()
                .UseSqlite(@"Data Source=C:\Proyectos\Practicas\mibasededatos.db;")
                .Options;

            var dbContext = new PersonaDBContext(opciones);
            dbContext.Database.EnsureCreated();

            return dbContext;
        }
    }
}
