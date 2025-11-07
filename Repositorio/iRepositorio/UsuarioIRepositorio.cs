using API_Curso.VSCode.webapi.Modelos;
using API_Curso.VSCode.webapi.Modelos.Dtos;

namespace API_Curso.VSCode.webapi.Repositorio.IRepositorio
{
  public interface IUsuarioRepositorio
  {
    ICollection<AppUsuario> GetUsuarios();
    AppUsuario GetUsuario(string usuarioId);
    bool IsUniqueUser(string usuario);
    Task<UsuarioLoginRespuestaDto> Login(UsuarioLoginDto usuarioLoginDto);
    Task<UsuarioDatosDto> Registro(UsuarioRegistroDto usuarioRegistroDto);
    
  }
}