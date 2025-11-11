using Microsoft.EntityFrameworkCore;
using Net.Practicas.Personas.Domain.Entities;

namespace Net.Practicas.Personas.Infraestructure.Persistence
{
    public class PersonaDBContext(DbContextOptions<PersonaDBContext> options) : DbContext(options)
    {
        public DbSet<PersonaEntity> Personas { get; set; }
    }
}
