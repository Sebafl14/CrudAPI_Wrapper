namespace CrudAPI_Wrapper.DTOs
{
    public class MonchiPhotoDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;

        // Datos del Fotógrafo
        public int PhotographerId { get; set; }
        public string? PhotographerName { get; set; } // <--- La propiedad calculada
    }
}
