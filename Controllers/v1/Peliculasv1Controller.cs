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
  [Route("api/v{version:apiVersion}/peliculas")]
  [ApiController]
  [ApiVersion("1.0")]
  public class PeliculasV1Controller : ControllerBase
  {
    private readonly IPeliculaRepositorio _plRepo; // acceder al repositorio
    private readonly IMapper _mapper; // acceder al mapper

    public PeliculasV1Controller(IPeliculaRepositorio plRepo, IMapper mapper)
    {
      _plRepo = plRepo;
      _mapper = mapper;
    }

    // v1
    // [HttpGet]
    // [AllowAnonymous]
    // [ProducesResponseType(StatusCodes.Status403Forbidden)]
    // [ProducesResponseType(StatusCodes.Status200OK)]
    // public IActionResult GetPeliculas()
    // {
    //   var listaPeliculas = _plRepo.GetPeliculas();
    //   var listaPeliculasDto = new List<PeliculaDto>();
    //   foreach (var lista in listaPeliculas)
    //   {
    //     listaPeliculasDto.Add(_mapper.Map<PeliculaDto>(lista));
    //   }
    //   return Ok(listaPeliculasDto);
    // }
    // }

    // v2 con paginacion
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetPeliculas([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
      try
      {
        var totalPeliculas = _plRepo.GetTotalPeliculas();
        var peliculas = _plRepo.GetPeliculas(pageNumber, pageSize);
        if (peliculas == null || !peliculas.Any()) return NotFound("No se encontraron peliculas");

        var peliculasDto = peliculas.Select(p => _mapper.Map<PeliculaDto>(p)).ToList();

        var response = new
        {
          PageNumber = pageNumber,
          PageSize = pageSize,
          TotalPages = (int)Math.Ceiling(totalPeliculas / (double)pageSize),
          TotalItems = totalPeliculas,
          Items = peliculasDto
        };

        return Ok(response);
      }
      catch (System.Exception)
      {
        return StatusCode(StatusCodes.Status500InternalServerError, "Error recuperando datos de la aplicacion");
      }
    }

    [HttpGet("{peliculaId:int}", Name = "GetPelicula")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetPelicula(int peliculaId)
    {
      var itemPelicula = _plRepo.GetPelicula(peliculaId);
      if (itemPelicula == null) return NotFound();

      var itemPeliculaDto = _mapper.Map<PeliculaDto>(itemPelicula);
      return Ok(itemPeliculaDto);
    }

    [HttpPost]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(201, Type = typeof(PeliculaDto))]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult CrearPelicula([FromForm] CrearPeliculaDto crearPeliculaDto)
    {
      if (!ModelState.IsValid) return BadRequest(ModelState);
      if (crearPeliculaDto == null) return BadRequest(ModelState);

      if (_plRepo.ExistePelicula(crearPeliculaDto.Nombre))
      {
        ModelState.AddModelError("", "La pelicula ya existe");
        return StatusCode(404, ModelState);
      }

      var pelicula = _mapper.Map<Pelicula>(crearPeliculaDto);

      // if (!_plRepo.CrearPelicula(pelicula))
      // {
      //   ModelState.AddModelError("", $"Algo salio mal guardando el registro {pelicula.Nombre}");
      //   return StatusCode(500, ModelState);
      // }

      //subida de archivo
      if (crearPeliculaDto.Imagen != null)
      {
        // con el id cambia el nombre si se sube archivos con mismo nombre
        string nombreArchivo = pelicula.Id + System.Guid.NewGuid().ToString() + Path.GetExtension(crearPeliculaDto.Imagen.FileName);

        string rutaArchivo = @"wwwroot\ImagenesPeliculas\" + nombreArchivo;

        var ubicacionDirectorio = Path.Combine(Directory.GetCurrentDirectory(), rutaArchivo);

        FileInfo file = new FileInfo(ubicacionDirectorio);
        if (file.Exists)
        {
          file.Delete();
        }
        using (var fileStream = new FileStream(ubicacionDirectorio, FileMode.Create))
        {
          crearPeliculaDto.Imagen.CopyTo(fileStream);
        }

        var baseUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host.Value}{HttpContext.Request.PathBase.Value}";

        pelicula.RutaImagen = baseUrl + "/ImagenesPeliculas/" + nombreArchivo;
        pelicula.RutaLocalImagen = rutaArchivo;
      }
      else
      {
        pelicula.RutaImagen = "https://placehold.co/600x400";
      }

      _plRepo.CrearPelicula(pelicula);
      return CreatedAtRoute("GetPelicula", new { peliculaId = pelicula.Id }, pelicula);
    }

    [Authorize(Roles = "admin")]
    [HttpPatch("{peliculaId:int}", Name = "ActualizarPatchPelicula")] // patch actualiza 1 campo, put actualiza varios
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult ActualizarPatchPelicula(int peliculaId, [FromForm] ActualizarPeliculaDto actualizarPeliculaDto)
    {
      if (!ModelState.IsValid) return BadRequest(ModelState);
      if (actualizarPeliculaDto == null || peliculaId != actualizarPeliculaDto.Id) return BadRequest(ModelState);

      var peliculaExistente = _plRepo.GetPelicula(peliculaId);
      if (peliculaExistente == null) return NotFound($"No se encontro la pelicula {peliculaId}");

      var pelicula = _mapper.Map<Pelicula>(actualizarPeliculaDto);

      // if (!_plRepo.ActualizarPelicula(pelicula))
      // {
      //   ModelState.AddModelError("", $"Algo salio mal actualizando el registro {pelicula.Nombre}");
      //   return StatusCode(500, ModelState);
      // }


      //subida de archivo
      if (actualizarPeliculaDto.Imagen != null)
      {
        // con el id cambia el nombre si se sube archivos con mismo nombre
        string nombreArchivo = pelicula.Id + System.Guid.NewGuid().ToString() + Path.GetExtension(actualizarPeliculaDto.Imagen.FileName);

        string rutaArchivo = @"wwwroot\ImagenesPeliculas\" + nombreArchivo;

        var ubicacionDirectorio = Path.Combine(Directory.GetCurrentDirectory(), rutaArchivo);

        FileInfo file = new FileInfo(ubicacionDirectorio);
        if (file.Exists)
        {
          file.Delete();
        }
        using (var fileStream = new FileStream(ubicacionDirectorio, FileMode.Create))
        {
          actualizarPeliculaDto.Imagen.CopyTo(fileStream);
        }

        var baseUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host.Value}{HttpContext.Request.PathBase.Value}";

        pelicula.RutaImagen = baseUrl + "/ImagenesPeliculas/" + nombreArchivo;
        pelicula.RutaLocalImagen = rutaArchivo;
      }
      else
      {
        pelicula.RutaImagen = "https://placehold.co/600x400";
      }


      _plRepo.ActualizarPelicula(pelicula);
      return NoContent();
    }

    [Authorize(Roles = "admin")]
    [HttpDelete("{peliculaId:int}", Name = "BorrarPelicula")] // patch actualiza 1 campo, put actualiza varios
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult BorrarPelicula(int peliculaId)
    {
      if (!_plRepo.ExistePelicula(peliculaId)) return NotFound();

      var pelicula = _plRepo.GetPelicula(peliculaId);
      if (!_plRepo.BorrarPelicula(pelicula))
      {
        ModelState.AddModelError("", $"Algo salio mal borrando el registro {pelicula.Nombre}");
        return StatusCode(500, ModelState);
      }

      return NoContent();
    }

    [HttpGet("GetPeliculaEnCategoria/{categoriaId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult GetPeliculaEnCategoria(int categoriaId)
    {
      try
      {
        var listaPeliculas = _plRepo.GetPeliculasEnCategoria(categoriaId);
        if (listaPeliculas == null || !listaPeliculas.Any()) return NotFound($"No se encontro peliculas en la categoria {categoriaId}");

        var itemPelicula = listaPeliculas.Select(pelicula => _mapper.Map<PeliculaDto>(pelicula)).ToList();

        // foreach (var pelicula in listaPeliculas)
        // {
        //   itemPelicula.Add(_mapper.Map<PeliculaDto>(pelicula));
        // }

        return Ok(itemPelicula);
      }
      catch (System.Exception)
      {
        return StatusCode(StatusCodes.Status500InternalServerError, "Error recuperando datos de peliculas");
        throw;
      }
    }

    [HttpGet("Buscar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult Buscar(string nombre)
    {
      try
      {
        var peliculas = _plRepo.BuscarPelicula(nombre);
        if (!peliculas.Any()) return NotFound($"No se encontro peliculas con nombre {nombre}");

        var peliculasDto = _mapper.Map<IEnumerable<PeliculaDto>>(peliculas);

        return Ok(peliculasDto);
      }
      catch (System.Exception)
      {
        return StatusCode(StatusCodes.Status500InternalServerError, "Error recuperando datos de peliculas");
      }
    }

  }
}