using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Leccionn_ABAD_ABAD_CRUZ.Contex
{
    public class General_Context : DbContext
    {
        public DbSet<Models.Perro> Perros => Set<Models.Perro>();
        public DbSet<Models.Gato> Gatos => Set<Models.Gato>();
        public DbSet<Models.Cerdo> Cerdos => Set<Models.Cerdo>();
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //WINDOWS AUTHENTICATION
            optionsBuilder.UseSqlServer("Server=DESKTOP-7AAG0E9\\MSSQLSERVER01;Database=VETERINARIA3;Trusted_Connection=True;TrustServerCertificate=True;");

            //SQL SERVER AUTHENTICATION
            //optionsBuilder.UseSqlServer("Server=LT-EMANOSALVAS;Database=CRUD_ISTLC;User Id=sa;Password=R3pr3s3ntac10n3s.2024;TrustServerCertificate=True;");
        }

    }
}
