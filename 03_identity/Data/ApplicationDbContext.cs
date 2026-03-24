using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using _03_identity.Models;

namespace _03_identity.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<Alumnos> Alumnos { get; set; }

        public DbSet<Carreras> Carreras { get; set; }
        
    }
}

