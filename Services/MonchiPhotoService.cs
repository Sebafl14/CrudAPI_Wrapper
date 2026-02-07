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
        private readonly AppDbContext _context;

        public MonchiPhotoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<MonchiPhotoDto>> GetAll()
        {
            return await _context.MonchiPhotos
                .Include(p => p.Photographer)
                .Select(p => new MonchiPhotoDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    ImageUrl = p.ImageUrl,
                    PhotographerId = p.PhotographerId,
                    // Aquí llenamos el nombre automáticamente
                    PhotographerName = p.Photographer != null ? p.Photographer.Name : "Desconocido"
                })
                .ToListAsync();
        }

        public async Task<MonchiPhotoDto?> GetById(int id)
        {
            return await _context.MonchiPhotos
                .Where(p => p.Id == id)
                .Select(p => new MonchiPhotoDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    ImageUrl = p.ImageUrl,
                    PhotographerId = p.PhotographerId,
                    PhotographerName = p.Photographer != null ? p.Photographer.Name : "Desconocido"
                })
                .FirstOrDefaultAsync();
        }

        public async Task<MonchiPhotoDto> Create(MonchiPhotoDto dto)
        {
            var entity = new MonchiPhoto
            {
                Title = dto.Title,
                Description = dto.Description,
                ImageUrl = dto.ImageUrl,
                PhotographerId = dto.PhotographerId
            };

            _context.MonchiPhotos.Add(entity);
            await _context.SaveChangesAsync();

            dto.Id = entity.Id;
            return dto;
        }

        public async Task<MonchiPhotoDto?> Update(int id, MonchiPhotoDto dto)
        {
            var existe = await _context.MonchiPhotos
                                       .FindAsync(id);

            if (existe == null)
            {
                return null;
            }

            existe.Title = dto.Title;
            existe.Description = dto.Description;
            existe.ImageUrl = dto.ImageUrl;
            existe.PhotographerId = dto.PhotographerId;

            await _context.SaveChangesAsync();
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

            _context.MonchiPhotos.Remove(existe);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}