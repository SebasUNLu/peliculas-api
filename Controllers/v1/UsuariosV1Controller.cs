using System.Net;
using API_Curso.VSCode.webapi.Modelos;
using API_Curso.VSCode.webapi.Modelos.Dtos;
using API_Curso.VSCode.webapi.Repositorio.IRepositorio;
using Asp.Versioning;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_Curso.VSCode.webapi.Controllers.v1
{
  [Route("api/v{version:apiVersion}/usuarios")]
  [ApiController]
  // [ApiVersion("1.0")]
  public class UsuariosV1Controller : ControllerBase
  {
    private readonly IUsuarioRepositorio _usRepo; // acceder al repositorio
    private readonly IMapper _mapper; // acceder al mapper
    protected RespuestaAPI _respuestaAPI;

    public UsuariosV1Controller(IUsuarioRepositorio usRepo, IMapper mapper)
    {
      _usRepo = usRepo;
      _mapper = mapper;
      this._respuestaAPI = new();
    }

    [HttpGet]
    [Authorize(Roles = "admin")]
    [ResponseCache(CacheProfileName = "PorDefecto20Segundos")]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetUsuarios()
    {
      var listaUsuarios = _usRepo.GetUsuarios();
      var listaUsuariosDto = new List<UsuarioDto>();
      foreach (var lista in listaUsuarios)
        listaUsuariosDto.Add(_mapper.Map<UsuarioDto>(lista));

      return Ok(listaUsuariosDto);
    }

    [HttpGet("{usuarioId}", Name = "GetUsuario")]
    [Authorize(Roles = "admin")]
    [ResponseCache(CacheProfileName = "PorDefecto20Segundos")]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetUsuario(string usuarioId)
    {
      var itemUsuario = _usRepo.GetUsuario(usuarioId);
      if (itemUsuario == null) return NotFound();

      var itemUsuarioDto = _mapper.Map<UsuarioDto>(itemUsuario);
      return Ok(itemUsuarioDto);
    }

    [HttpPost("registro")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Registro([FromBody] UsuarioRegistroDto usuarioRegistroDto)
    {
      bool validarNombreUsuarioUnico = _usRepo.IsUniqueUser(usuarioRegistroDto.NombreUusario);
      if (!validarNombreUsuarioUnico)
      {
        _respuestaAPI.StatusCode = HttpStatusCode.BadRequest;
        _respuestaAPI.IsSuccess = false;
        _respuestaAPI.ErrorMessage.Add("El nombre de usuario ya existe");
        return BadRequest(_respuestaAPI);
      }

      var usuario = await _usRepo.Registro(usuarioRegistroDto);
      if (usuario == null)
      {
        _respuestaAPI.StatusCode = HttpStatusCode.BadRequest;
        _respuestaAPI.IsSuccess = false;
        _respuestaAPI.ErrorMessage.Add("Error en el registro");
        return BadRequest(_respuestaAPI);
      }

      _respuestaAPI.StatusCode = HttpStatusCode.OK;
      _respuestaAPI.IsSuccess = true;
      return Ok(_respuestaAPI);
    }

    [HttpPost("Login")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Login([FromBody] UsuarioLoginDto usuarioLoginDto)
    {
      var respuestaLogin = await _usRepo.Login(usuarioLoginDto);

      if (respuestaLogin.Usuario == null || string.IsNullOrEmpty(respuestaLogin.Token))
      {
        _respuestaAPI.StatusCode = HttpStatusCode.BadRequest;
        _respuestaAPI.IsSuccess = false;
        _respuestaAPI.ErrorMessage.Add("El nombre de usuario o password son incorrectos");
        return BadRequest(_respuestaAPI);
      }

      _respuestaAPI.StatusCode = HttpStatusCode.OK;
      _respuestaAPI.IsSuccess = true;
      _respuestaAPI.Result = respuestaLogin;
      return Ok(_respuestaAPI);
    }


  }
}