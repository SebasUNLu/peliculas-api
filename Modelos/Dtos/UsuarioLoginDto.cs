using System.ComponentModel.DataAnnotations;

namespace API_Curso.VSCode.webapi.Modelos.Dtos
{
  public class UsuarioLoginDto
  {
    [Required(ErrorMessage = "El usuario es obligatorio")]
    public string NombreUusario { get; set; }
    [Required(ErrorMessage = "El password es obligatorio")]
    public string Password { get; set; }
  }
}