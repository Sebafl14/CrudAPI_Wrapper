using CrudAPI_Wrapper.DTOs;

namespace CrudAPI_Wrapper.Services
{
    public interface IMonchiPhotoService
    {
        // Definimos que hace, no como lo hace
        Task<List<MonchiPhotoDto>> GetAll();
        Task<MonchiPhotoDto?> GetById(int id);
        Task<MonchiPhotoDto> Create(MonchiPhotoDto dto);
        Task<MonchiPhotoDto?> Update(int id, MonchiPhotoDto dto);
        Task<bool> Delete(int id);
    }
}
