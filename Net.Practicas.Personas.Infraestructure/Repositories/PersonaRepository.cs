using Microsoft.EntityFrameworkCore;
using Net.Practicas.Personas.Application.Interfaces.Repositories;
using Net.Practicas.Personas.Domain.Entities;
using Net.Practicas.Personas.Domain.Exceptions;
using Net.Practicas.Personas.Infraestructure.Persistence;

namespace Net.Practicas.Personas.Infraestructure.Repositories
{
    public class PersonaRepository : IPersonaRepository
    {
        private readonly PersonaDBContext _dbContext;
        public PersonaRepository(PersonaDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<PersonaEntity>> ConsultarRegistrosAsync()
        {
            var entities = await _dbContext.Personas.AsNoTracking().ToListAsync();
            return entities;
        }

        public async Task<PersonaEntity?> ConsultarPorIdAsync(long id)
        {
            var personaEntity = await _dbContext.Personas.FindAsync(id);
            return personaEntity;
        }
        public async Task<bool> EliminarRegistroAsync(PersonaEntity personaEntity)
        {
            _dbContext.Personas.Remove(personaEntity);
            var result = await _dbContext.SaveChangesAsync();
            return result > 0;
        }
        public async Task<bool> ActualizarRegistroAsync(PersonaEntity personaEntity)
        {
            personaEntity.FechaModificacion = DateTime.Now;
            _dbContext.Personas.Entry(personaEntity).State = EntityState.Modified;
            var result = await _dbContext.SaveChangesAsync();
            return result > 0;
        }
        public async Task<PersonaEntity> RegistroAsync(PersonaEntity personaEntity)
        {
            try
            {
                personaEntity.FechaCreacion ??= DateTime.Now;
                var entity = await _dbContext.AddAsync(personaEntity);
                await _dbContext.SaveChangesAsync();
                return entity.Entity;
            }
            catch (DbUpdateException ex)
            {
                string[] duplicateMessages = {
                    "UNIQUE constraint failed",
                    "Cannot insert duplicate key row"
                };

                if (duplicateMessages.Any(m => ex.InnerException?.Message?.Contains(m) == true))
                {
                    throw new CurpNotUniqueException("El curp ya se encuentra asociado a un registro.", ex.InnerException!);
                }

                throw;
            }           
        }        
    }
}
