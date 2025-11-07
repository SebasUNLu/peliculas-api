using API_Curso.VSCode.webapi.Modelos;

namespace API_Curso.VSCode.webapi.Repositorio.IRepositorio
{
  public interface ICategoriaRepositorio
  {
    ICollection<Categoria> GetCategorias();
    Categoria GetCategoria(int CategoriaId);
    bool ExisteCategoria(int id);
    bool ExisteCategoria(string nombre);
    bool CrearCategoria(Categoria categoria);
    bool ActualizarCategoria(Categoria categoria);
    bool BorrarCategoria(Categoria categoria);
    bool Guardar();
    
  }
}