using API_Curso.VSCode.webapi.Modelos;
using API_Curso.VSCode.webapi.Modelos.Dtos;
using API_Curso.VSCode.webapi.Repositorio.IRepositorio;
using Asp.Versioning;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Curso.VSCode.webapi.Controllers.v1
{
  // [Route("api/[controller]")]
  [Route("api/v{version:apiVersion}/categorias")]
  // [ResponseCache(Duration = 20)]
  [ApiController]
  [ApiVersion("1.0")]
  public class CategoriasV1Controller : ControllerBase
  {
    private readonly ICategoriaRepositorio _ctRepo; // acceder al repositorio
    private readonly IMapper _mapper; // acceder al mapper

    public CategoriasV1Controller(ICategoriaRepositorio ctRepo, IMapper mapper)
    {
      _ctRepo = ctRepo;
      _mapper = mapper;
    }

    [HttpGet]
    [AllowAnonymous]
    [ResponseCache(CacheProfileName = "PorDefecto20Segundos")]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetCategorias()
    {
      var listaCategorias = _ctRepo.GetCategorias();
      var listaCategoriasDto = new List<CategoriaDto>();
      foreach (var lista in listaCategorias)
      {
        listaCategoriasDto.Add(_mapper.Map<CategoriaDto>(lista));
      }
      return Ok(listaCategoriasDto);
    }
    
    [HttpGet("{categoriaId:int}", Name = "GetCategoria")]
    [AllowAnonymous]
    [ResponseCache(CacheProfileName = "PorDefecto20Segundos")]
    // [ResponseCache(Duration = 20)]
    // especificar que la respuesta No debe cachearse ni en cliente ni en servidor
    // [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetCategoria(int categoriaId)
    {
      var itemCategoria = _ctRepo.GetCategoria(categoriaId);
      if (itemCategoria == null) return NotFound();
      Console.WriteLine("aquie pasa");

      var itemCategoriaDto = _mapper.Map<CategoriaDto>(itemCategoria);
      return Ok(itemCategoriaDto);
    }

    [HttpPost]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult CrearCategoria([FromBody] CrearCategoriaDto crearCategoriaDto)
    {
      if (!ModelState.IsValid) return BadRequest(ModelState);
      if (crearCategoriaDto == null) return BadRequest(ModelState);

      if (_ctRepo.ExisteCategoria(crearCategoriaDto.Nombre))
      {
        ModelState.AddModelError("", "La categoria ya existe");
        return StatusCode(404, ModelState);
      }

      var categoria = _mapper.Map<Categoria>(crearCategoriaDto);
      if (!_ctRepo.CrearCategoria(categoria))
      {
        ModelState.AddModelError("", $"Algo salio mal guardando el registro {categoria.Nombre}");
        return StatusCode(500, ModelState);
      }

      return CreatedAtRoute("GetCategoria", new { categoriaId = categoria.Id }, categoria);
    }

    [Authorize(Roles = "admin")]
    [HttpPatch("{categoriaId:int}", Name = "ActualizarPatchCategoria")] // patch actualiza 1 campo, put actualiza varios
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult ActualizarPatchCategoria(int categoriaId, [FromBody] CategoriaDto categoriaDto)
    {
      if (!ModelState.IsValid) return BadRequest(ModelState);
      if (categoriaDto == null || categoriaId != categoriaDto.Id) return BadRequest(ModelState);

      var categoriaExistente = _ctRepo.GetCategoria(categoriaId);
      if (categoriaExistente == null) return NotFound($"No se encontro la categoria {categoriaId}");

      var categoria = _mapper.Map<Categoria>(categoriaDto);
      if (!_ctRepo.ActualizarCategoria(categoria))
      {
        ModelState.AddModelError("", $"Algo salio mal actualizando el registro {categoria.Nombre}");
        return StatusCode(500, ModelState);
      }
      return NoContent();
    }

    [Authorize(Roles = "admin")]
    [HttpPut("{categoriaId:int}", Name = "ActualizarPutCategoria")] // patch actualiza 1 campo, put actualiza varios
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult ActualizarPutCategoria(int categoriaId, [FromBody] CategoriaDto categoriaDto)
    {
      if (!ModelState.IsValid) return BadRequest(ModelState);
      if (categoriaDto == null || categoriaId != categoriaDto.Id) return BadRequest(ModelState);

      var categoriaExistente = _ctRepo.GetCategoria(categoriaId);
      if (categoriaExistente == null) return NotFound($"No se encontro la categoria {categoriaId}");

      var categoria = _mapper.Map<Categoria>(categoriaDto);
      if (!_ctRepo.ActualizarCategoria(categoria))
      {
        ModelState.AddModelError("", $"Algo salio mal actualizando el registro {categoria.Nombre}");
        return StatusCode(500, ModelState);
      }
      return NoContent();
    }

    [HttpDelete("{categoriaId:int}", Name = "BorrarCategoria")] // patch actualiza 1 campo, put actualiza varios
    [Authorize(Roles = "admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult BorrarCategoria(int categoriaId)
    {
      if (!_ctRepo.ExisteCategoria(categoriaId)) return NotFound();

      var categoria = _ctRepo.GetCategoria(categoriaId);
      if (!_ctRepo.BorrarCategoria(categoria))
      {
        ModelState.AddModelError("", $"Algo salio mal borrando el registro {categoria.Nombre}");
        return StatusCode(500, ModelState);
      }

      return NoContent();
    }
  }
}