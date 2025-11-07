using API_Curso.VSCode.webapi.Modelos;
using API_Curso.VSCode.webapi.Modelos.Dtos;
using AutoMapper;

namespace API_Curso.VSCode.webapi.PeliculasMappers
{
  public class PeliculasMapper : Profile
  {
    public PeliculasMapper()
    {
      CreateMap<Categoria, CategoriaDto>().ReverseMap();
      CreateMap<Categoria, CrearCategoriaDto>().ReverseMap();
      CreateMap<Pelicula, PeliculaDto>().ReverseMap();
      CreateMap<Pelicula, CrearPeliculaDto>().ReverseMap();
      CreateMap<Pelicula, ActualizarPeliculaDto>().ReverseMap();
      CreateMap<Usuario, UsuarioDto>().ReverseMap();
      CreateMap<AppUsuario, UsuarioDatosDto>().ReverseMap();
      CreateMap<AppUsuario, UsuarioDto>().ReverseMap();
    }
  }
}
