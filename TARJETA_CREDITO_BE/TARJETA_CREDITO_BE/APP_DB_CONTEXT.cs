using Microsoft.EntityFrameworkCore;
using TARJETA_CREDITO_BE.MODELO;

namespace TARJETA_CREDITO_BE
{
    public class APP_DB_CONTEXT: DbContext
    {
        public DbSet<TARJETA_CREDITO> TARJETA_DB { get; set; } 

        public APP_DB_CONTEXT(DbContextOptions<APP_DB_CONTEXT> options) : base(options) { }


    }
}
