namespace CrudAPI_Wrapper.DTOs
{
    public class ResponseDto
    {
        public object? Data { get; set; }           // Aquí viaja la info real
        public bool IsSuccess { get; set; } = true; // Bandera de éxito
        public string Message { get; set; } = "";   // Mensajes de error
    }
}
