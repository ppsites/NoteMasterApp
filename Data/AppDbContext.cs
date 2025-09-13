using Microsoft.EntityFrameworkCore;
using NotesApp.Models;

namespace NotesApp.Data
{
    
        public class AppDbContext : DbContext
        {
            public DbSet<Note> Notes { get; set; }

            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=NotesAppDb;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }
    
}
