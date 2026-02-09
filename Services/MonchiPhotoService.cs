using Microsoft.EntityFrameworkCore;
using CrudAPI_Wrapper.Context;
using CrudAPI_Wrapper.DTOs;
using CrudAPI_Wrapper.Entities;
using CrudAPI_Wrapper.Services;
using Microsoft.Identity.Client;

namespace CrudAPI_Wrapper.Services
{
    public class MonchiPhotoService : IMonchiPhotoService
    {
        private readonly AppDbContext _context; // variable privada; readonly indica que la variable solo puede asignarse una vez:
                                                // En el momento de la declaracion o dentro del constructor de la clase.
                                                

        public MonchiPhotoService(AppDbContext context)
        {
            _context = context;                 // Aca estamos haciendo una asignacion de la variable dentro del constructor
                                                // _context almacena una referencia a un objeto AppDbContext, que representa la conexion con bd.
        }

        // --- METODO PARA OBTENER TODAS LAS FOTOS ---
        public async Task<List<MonchiPhotoDto>> GetAll()
        {
            return await _context.MonchiPhotos  // Interaccion EF: es un DbSet. Representa la tabla completa en la base de datos; es
                                                // como hacer un SELECT * FROM MonchiPhotos, pero no se ejecuta todavia

                .Include(p => p.Photographer)   // EF + LINQ: equivale a un LEFT JOIN Photographers ON...; le dice a la bd q cuando traiga la foto,
                                                // tambien incluya los datos del fotografo asociado

                .Select(p => new MonchiPhotoDto // LINQ - Proyeccion (traigo lo que necesito): transformamos los datos; toma una MonchiPhoto (entidad)
                                                // y la convierte en MonchiPhotoDTO. La expresion lambda (p => ...) se lee como 'Para cada elemento
                                                // 'p' (foto) en la lista, crea un nuevo objeto DTO'
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    ImageUrl = p.ImageUrl,
                    PhotographerId = p.PhotographerId,
                    // Aquí llenamos el nombre automáticamente
                    PhotographerName = p.Photographer != null ? p.Photographer.Name : "Desconocido"
                })
                .ToListAsync();                 // LINQ usa Ejecucion Diferida: solo hemos construido hasta aca la consulta en memoria; al llegar al
                                                // .ToListAsync(), EF traduce todo a SQL, lo envia al servidor, espera los datos y devuelve la lista.
        }

        // --- METODO PARA OBTENER UNA FOTO POR ID ---
        public async Task<MonchiPhotoDto?> GetById(int id)
        {
            return await _context.MonchiPhotos
                .Where(p => p.Id == id)         // LINQ: se traduce a un WHERE Id = @id; filtra la foto por su ID
                .Select(p => new MonchiPhotoDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    ImageUrl = p.ImageUrl,
                    PhotographerId = p.PhotographerId,
                    PhotographerName = p.Photographer != null ? p.Photographer.Name : "Desconocido"
                })
                .FirstOrDefaultAsync();         // Intenta tomar el primer elemento de la lista filtrada; si no encuentra nada, devuelve null.
        }

        // --- METODO PARA CREAR UNA NUEVA FOTO ---
        public async Task<MonchiPhotoDto> Create(MonchiPhotoDto dto) // El flujo es inverso: DTO --> Entidad
        {
            var entity = new MonchiPhoto
            {
                Title = dto.Title,
                Description = dto.Description,
                ImageUrl = dto.ImageUrl,
                PhotographerId = dto.PhotographerId
            };

            _context.MonchiPhotos.Add(entity);  // No se ha guardado nada en la bd todavia; el estado de la entidad pasa a ser 'Added' (Agregado);
                                                // EF la tiene en memoria pero no ha hecho el INSERT en la bd.

            await _context.SaveChangesAsync();  // aca EF abre la conexion, inicia una tx, envia el INSERT INTO..., espera la confirmacion y cierra la conexion. 

            dto.Id = entity.Id;                 // Después de guardar, EF actualiza la propiedad Id de la entidad con el valor generado por la base de datos (si es Identity/AutoIncrement).
                                                // Entonces, asignamos ese Id al DTO para que el cliente tenga la referencia del nuevo recurso creado.
            return dto;
        }


        // --- METODO PARA ACTUALIZAR UNA FOTO EXISTENTE ---
        public async Task<MonchiPhotoDto?> Update(int id, MonchiPhotoDto dto)
        {
            var existe = await _context.MonchiPhotos
                                       .FindAsync(id); // Es mas rapido que WHERE pq busca por PK; se traduce a un SELECT TOP 1 * FROM MonchiPhotos WHERE Id = @id;
                                                       // Ademas, si el dato ya estaba en memoria, no va a la bd, sino que lo devuelve directamente (cache de primer nivel de EF).

            if (existe == null)
            {
                return null;
            }

            existe.Title = dto.Title;
            existe.Description = dto.Description;
            existe.ImageUrl = dto.ImageUrl;
            existe.PhotographerId = dto.PhotographerId;

            await _context.SaveChangesAsync();  // ¿Cómo sabe EF que debe guardar? EF vigila todos los objetos que traes de la bd. Cuando haces SaveChangesAsync(),
                                                // EF compara la foto original con la modificada, detecta qué cambió y genera un SQL UPDATE solo para las columnas que tocaste.
            return dto;
        }

        public async Task<bool> Delete(int id)
        {
            var existe = await _context.MonchiPhotos
                                       .FindAsync(id);
            if (existe == null)
            {
                return false;
            }

            _context.MonchiPhotos.Remove(existe);   // EF marca la entidad como 'Deleted' (Eliminada); no se ha ejecutado el DELETE en la bd todavía.
            await _context.SaveChangesAsync();      // EF abre la conexion, inicia una tx, envia el DELETE FROM MonchiPhotos WHERE Id = @id, espera la confirmacion y cierra la conexion.
            return true;
        }
    }
}