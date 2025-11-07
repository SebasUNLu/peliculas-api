using API_Curso.VSCode.webapi.Modelos;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace API_Curso.VSCode.webapi.Data
{
  // public class ApplicationDbContext : DbContext
  // el contexto que ahora usa identity debe pasarse el AppUsuario
  public class ApplicationDbContext : IdentityDbContext<AppUsuario>
  {
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    { }

    // 
    protected override void OnModelCreating(ModelBuilder builder)
    {
      base.OnModelCreating(builder);
    }

    // Aqui se pasan todos los modelos (entidades)
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Pelicula> Pelicula { get; set; }
    public DbSet<Usuario> Usuario { get; set; }
    public DbSet<AppUsuario> AppUsuario { get; set; }
    

  }

}
