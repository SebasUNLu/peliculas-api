using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace API_Curso.VSCode.webapi.Modelos
{
  public class AppUsuario : IdentityUser
  {
    // varios campos se definen en IdentityUser. 
    // Aca podemos seguir agregando los nuestros
    public string Nombre { get; set; }
  }
}