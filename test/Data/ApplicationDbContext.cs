namespace test.Data;

//para manejar el contexto de la base de datos, creado por IA
using Microsoft.EntityFrameworkCore;
using test.Models;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Comment> Comments { get; set; }
}