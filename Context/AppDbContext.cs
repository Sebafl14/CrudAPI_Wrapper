using Microsoft.EntityFrameworkCore;
using CrudAPI_Wrapper.Entities;

namespace CrudAPI_Wrapper.Context
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {
        }
        
        public DbSet<MonchiPhoto> MonchiPhotos { get; set; }
        public DbSet<Photographer> Photographers { get; set; }
    }
}
