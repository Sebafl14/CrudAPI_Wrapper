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

//¿Por qué existe esto?

// Si usáramos la Entidad MonchiPhoto directamente, tendríamos la propiedad Photographer completa (con Edad, Ciudad, etc.).

//El DTO actúa como un filtro: Solo dejamos pasar el PhotographerName. Es una medida de seguridad (no exponemos datos extra) y de rendimiento (menos bytes viajando por internet).