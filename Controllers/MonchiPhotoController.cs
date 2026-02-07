using Microsoft.AspNetCore.Mvc;
using CrudAPI_Wrapper.Services; // Para IMonchiPhotoService
using CrudAPI_Wrapper.DTOs;     // Para ResponseDto

namespace CrudAPI_Wrapper.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MonchiPhotoController : ControllerBase
    {
        private readonly IMonchiPhotoService _service;
        private ResponseDto _response;

        public MonchiPhotoController(IMonchiPhotoService service)
        {
            _service = service;
            _response = new ResponseDto();
        }

        [HttpGet]
        public async Task<ResponseDto> GetAll()
        {
            try
            {
                _response.Data = await _service.GetAll();
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [HttpGet("{id}")]
        public async Task<ResponseDto> GetById(int id)
        {
            try
            {
                var result = await _service.GetById(id);
                if (result == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "No encontrado";
                    return _response;
                }
                _response.Data = result;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [HttpPost]
        public async Task<ResponseDto> Create([FromBody] MonchiPhotoDto dto)
        {
            try
            {
                _response.Data = await _service.Create(dto);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [HttpPut("{id}")]
        public async Task<ResponseDto> Update(int id, MonchiPhotoDto dto)
        {
            try
            {
                // Validación de seguridad: ID de URL debe coincidir con ID del cuerpo
                if (id != dto.Id)
                {
                    _response.IsSuccess = false;
                    _response.Message = "El ID de la URL no coincide con el ID del objeto.";
                    return _response;
                }

                var result = await _service.Update(id, dto);

                if (result == null)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Foto no encontrada para editar.";
                    return _response;
                }

                _response.Data = result;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [HttpDelete("{id}")]

        public async Task<ResponseDto> Delete(int id)
        {
            try
            {
                var borrado = await _service.Delete(id);

                if (!borrado)
                {
                    _response.IsSuccess = false;
                    _response.Message = "Foto no encontrada para borrar.";
                    return _response;
                }

                // Si se borró bien, Data puede ser null o un mensaje simple
                _response.Data = "Eliminado correctamente";
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }
    }
}