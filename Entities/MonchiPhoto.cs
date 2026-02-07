using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CrudAPI_Wrapper.Entities
{
    public class MonchiPhoto
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;

        // Clave foránea y Relación
        public int PhotographerId { get; set; }

        [ForeignKey("PhotographerId")]
        public Photographer? Photographer { get; set; }
    }
}
