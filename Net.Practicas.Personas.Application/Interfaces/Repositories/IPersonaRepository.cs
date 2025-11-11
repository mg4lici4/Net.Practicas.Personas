using Net.Practicas.Personas.Domain.Entities;

namespace Net.Practicas.Personas.Application.Interfaces.Repositories
{
    public interface IPersonaRepository
    {
        Task<PersonaEntity> RegistroAsync(PersonaEntity personaEntity);
        Task<IEnumerable<PersonaEntity>> ConsultarRegistrosAsync();
        Task<PersonaEntity?> ConsultarPorIdAsync(long id);
        Task<bool> EliminarRegistroAsync(PersonaEntity personaEntity);
        Task<bool> ActualizarRegistroAsync(PersonaEntity personaEntity);
    }
}
