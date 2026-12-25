using Microsoft.EntityFrameworkCore;

namespace TiendaRopa.Models
{
    public class Contexto : DbContext
    {

    

        public Contexto(DbContextOptions<Contexto> options) : base(options)
        {
        }
        public DbSet<Camisetas> Camisetas { get; set; }
        public DbSet<Carritos> Carritos { get; set; }
        
       

    }
}
