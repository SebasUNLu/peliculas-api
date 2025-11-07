using System.ComponentModel.DataAnnotations;

namespace API_Curso.VSCode.webapi.Modelos
{
  public class Usuario
  {
    [Key]
    public int Id { get; set; }
    public string NombreUusario { get; set; }
    public string Nombre { get; set; }
    public string Password { get; set; }
    public string Role { get; set; }
  }
}