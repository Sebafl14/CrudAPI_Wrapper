using System.ComponentModel.DataAnnotations;

namespace CrudAPI_Wrapper.Entities
{
    public class Photographer
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;

        // Relación: Un fotógrafo tiene muchas fotos
        public List<MonchiPhoto> Photos { get; set; } = new List<MonchiPhoto>();
    }
}
