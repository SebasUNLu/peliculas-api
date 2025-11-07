using API_Curso.VSCode.webapi.Modelos;
using API_Curso.VSCode.webapi.Modelos.Dtos;
using API_Curso.VSCode.webapi.Repositorio.IRepositorio;
using Asp.Versioning;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Curso.VSCode.webapi.Controllers.v2
{
  // [Route("api/[controller]")]
  [Route("api/v{version:apiVersion}/categorias")]
  // [ResponseCache(Duration = 20)]
  [ApiController]
  [ApiVersion("2.0")]
  public class CategoriasV2Controller : ControllerBase
  {
    private readonly ICategoriaRepositorio _ctRepo; // acceder al repositorio
    private readonly IMapper _mapper; // acceder al mapper

    public CategoriasV2Controller(ICategoriaRepositorio ctRepo, IMapper mapper)
    {
      _ctRepo = ctRepo;
      _mapper = mapper;
    }

    [HttpGet]
    public IEnumerable<string> Get()
    {
      return new string[] { "valor1", "valor2", "valor3" };
    }
  }
}