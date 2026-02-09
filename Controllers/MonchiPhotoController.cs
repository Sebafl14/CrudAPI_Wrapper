using Microsoft.AspNetCore.Mvc;
using CrudAPI_Wrapper.Services; // Para IMonchiPhotoService
using CrudAPI_Wrapper.DTOs;     // Para ResponseDto

namespace CrudAPI_Wrapper.Controllers
{
    [Route("api/[controller]")] // Aca definimos la URL
    [ApiController]             // Habilita validaciones automaticas y respuestas json
    public class MonchiPhotoController : ControllerBase
    {
        private readonly IMonchiPhotoService _service; // variable privada solo para lectura; readonly significa que la variable _service solo se puede asignar en el constructor
        private ResponseDto _response;

        public MonchiPhotoController(IMonchiPhotoService service) // Inyeccion de dependencias: Es el principio homónimo, la D de 'SOLID'. El constructor pide a la interfaz
                                                                  // IMonchiPhotoService,no a la clase concreta MonchiPhotoService. . El controlador no sabe como 
                                                                  // funciona el servicio, solo sabe qué hace. Desacoplamos el codigo.
        {
            _service = service;
            _response = new ResponseDto();
        }

        [HttpGet]
        public async Task<ResponseDto> GetAll()           // 'async Task<...>' indica que el metodo puede pausarse.
        {
            try
            {
                _response.Data = await _service.GetAll(); // await para pausar la ejecucion del controlador mientras el servicio va a la base de datos.
                                                          // La lista q recibimos por respuesta la metemos en _response.Data
            }
            catch (Exception ex)                          // Si la base de datos explota, el usuario no verá un error 500 horrible, sino un JSON limpio con
                                                          // isSuccess: false y el mensaje del error.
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
        public async Task<ResponseDto> Create([FromBody] MonchiPhotoDto dto)  // [FromBody] indica que el DTO se espera en el cuerpo de la solicitud HTTP, no en la URL o query string.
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