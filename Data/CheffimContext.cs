using Microsoft.EntityFrameworkCore;
using Cheffim.Models;

namespace Cheffim.Data
{
    public class CheffimContext : DbContext
    {
        public CheffimContext(DbContextOptions<CheffimContext> options)
            : base(options)
        {
        }

        public DbSet<Produto> Produtos { get; set; }
        public DbSet<PreferenciaUsuario> PreferenciasUsuarios { get; set; }

    }
}