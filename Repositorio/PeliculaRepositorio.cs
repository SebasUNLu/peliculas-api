using API_Curso.VSCode.webapi.Data;
using API_Curso.VSCode.webapi.Modelos;
using API_Curso.VSCode.webapi.Repositorio.IRepositorio;
using Microsoft.EntityFrameworkCore;

namespace API_Curso.VSCode.webapi.Repositorio
{
  public class PeliculaRepositorio : IPeliculaRepositorio
  {
    private readonly ApplicationDbContext _bd;

    public PeliculaRepositorio(ApplicationDbContext db)
    {
      _bd = db;
    }

    public bool ActualizarPelicula(Pelicula pelicula)
    {
      pelicula.FechaCreacion = DateTime.Now;
      var peliculaExistente = _bd.Pelicula.Find(pelicula.Id);
      if (peliculaExistente != null)
      {
        _bd.Entry(peliculaExistente).CurrentValues.SetValues(pelicula);
      }
      else
      {
        _bd.Pelicula.Update(pelicula);
      }
      return Guardar();
    }

    public bool BorrarPelicula(Pelicula pelicula)
    {
      _bd.Pelicula.Remove(pelicula);
      return Guardar();
    }

    public IEnumerable<Pelicula> BuscarPelicula(string nombre)
    {
      IQueryable<Pelicula> query = _bd.Pelicula;
      if (!string.IsNullOrEmpty(nombre))
      {
        query = query.Where(e => e.Nombre.Contains(nombre) || e.Descripcion.Contains(nombre));
      }
      return query.ToList();
    }

    public bool CrearPelicula(Pelicula pelicula)
    {
      pelicula.FechaCreacion = DateTime.Now;
      _bd.Pelicula.Add(pelicula);
      return Guardar();
    }

    public bool ExistePelicula(int id)
    {
      return _bd.Pelicula.Any(p => p.Id == id);
    }

    public bool ExistePelicula(string nombre)
    {
      bool valor = _bd.Pelicula.Any(p => p.Nombre.ToLower().Trim() == nombre.ToLower().Trim());
      return valor;
    }

    public Pelicula GetPelicula(int peliculaId)
    {
      return _bd.Pelicula.FirstOrDefault(p => p.Id == peliculaId);
    }

    // v1
    // public ICollection<Pelicula> GetPeliculas()
    // {
    //   return _bd.Pelicula.OrderBy(p => p.Nombre).ToList();
    // }

    // v2
    public ICollection<Pelicula> GetPeliculas(int pageNumber, int pageSize)
    {
      // skip saltea los N resultados de la lista, y Take toma los primeros M elementos de la lista
      return _bd.Pelicula.OrderBy(p => p.Nombre)
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToList();
    }
    
    public int GetTotalPeliculas()
    {
      return _bd.Pelicula.Count();
    }

    public ICollection<Pelicula> GetPeliculasEnCategoria(int catId)
    {
      return _bd.Pelicula.Include(ca => ca.Categoria).Where(ca => ca.categoriaId == catId).ToList();
    }

    public bool Guardar()
    {
      return _bd.SaveChanges() >= 0 ? true : false;
    }
  }
}