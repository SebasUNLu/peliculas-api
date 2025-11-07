using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using API_Curso.VSCode.webapi.Data;
using API_Curso.VSCode.webapi.Modelos;
using API_Curso.VSCode.webapi.Modelos.Dtos;
using API_Curso.VSCode.webapi.Repositorio.IRepositorio;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using XSystem.Security.Cryptography;

namespace API_Curso.VSCode.webapi.Repositorio
{
  public class UsuarioRepositorio : IUsuarioRepositorio
  {
    private readonly ApplicationDbContext _bd;
    private string claveSecreta;
    private readonly UserManager<AppUsuario> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IMapper _mapper;

    public UsuarioRepositorio(ApplicationDbContext db, IConfiguration config, UserManager<AppUsuario> userManager, RoleManager<IdentityRole> roleManager, IMapper mapper)
    {
      _bd = db;
      _userManager = userManager;
      _roleManager = roleManager;
      _mapper = mapper;
      claveSecreta = config.GetValue<string>("ApiSettings:ClaveSecreta");
    }

    public ICollection<AppUsuario> GetUsuarios()
    {
      return _bd.AppUsuario.OrderBy(c => c.UserName).ToList();
    }

    public AppUsuario GetUsuario(string usuarioId)
    {
      return _bd.AppUsuario.FirstOrDefault(u => u.Id == usuarioId);
    }

    public bool IsUniqueUser(string usuario)
    {
      var usuarioBD = _bd.AppUsuario.FirstOrDefault(u => u.UserName == usuario);
      if (usuarioBD == null) return true;
      return false;
    }

    public async Task<UsuarioLoginRespuestaDto> Login(UsuarioLoginDto usuarioLoginDto)
    {
      // var passwordEncriptado = ObtenerMD5(usuarioLoginDto.Password);
      var usuario = _bd.AppUsuario.FirstOrDefault(
        u => u.UserName.ToLower() == usuarioLoginDto.NombreUusario.ToLower());
      bool isValid = await _userManager.CheckPasswordAsync(usuario, usuarioLoginDto.Password);
      // validamos si el usuario no existe con la combinacion de usuario y contraseña
      if (usuario == null || !isValid)
        return new UsuarioLoginRespuestaDto()
        {
          Token = "",
          Usuario = null
        };

      // existe el usuario
      var roles = await _userManager.GetRolesAsync(usuario);
      var manejadorToken = new JwtSecurityTokenHandler();
      var key = Encoding.ASCII.GetBytes(claveSecreta);

      var tokenDescriptor = new SecurityTokenDescriptor
      {
        Subject = new ClaimsIdentity(new Claim[]
        {
          new Claim(ClaimTypes.Name, usuario.UserName.ToString()),
          new Claim(ClaimTypes.Role, roles.FirstOrDefault()),
        }),
        Expires = DateTime.UtcNow.AddDays(7),
        SigningCredentials = new(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
      };

      var token = manejadorToken.CreateToken(tokenDescriptor);
      UsuarioLoginRespuestaDto usuarioLoginRespuestaDto = new UsuarioLoginRespuestaDto
      {
        Token = manejadorToken.WriteToken(token),
        Usuario = _mapper.Map<UsuarioDatosDto>(usuario)
      };

      return usuarioLoginRespuestaDto;

    }

    public async Task<UsuarioDatosDto> Registro(UsuarioRegistroDto usuarioRegistroDto)
    {
      // var passwordEncriptada = ObtenerMD5(usuarioRegistroDto.Password);
      AppUsuario usuario = new AppUsuario()
      {
        UserName = usuarioRegistroDto.NombreUusario,
        Email = usuarioRegistroDto.NombreUusario, // username e email osn el mismo
        NormalizedEmail = usuarioRegistroDto.NombreUusario.ToUpper(),
        Nombre = usuarioRegistroDto.Nombre
      };

      var result = await _userManager.CreateAsync(usuario, usuarioRegistroDto.Password);
      if (result.Succeeded)
      {
        if (!_roleManager.RoleExistsAsync("admin").GetAwaiter().GetResult())
        {
          await _roleManager.CreateAsync(new IdentityRole("admin"));
          await _roleManager.CreateAsync(new IdentityRole("registrado"));
        }

        await _userManager.AddToRoleAsync(usuario, "Admin");
        var usuarioRetornado = _bd.AppUsuario.FirstOrDefault(u => u.UserName == usuarioRegistroDto.NombreUusario);
        return _mapper.Map<UsuarioDatosDto>(usuarioRetornado);
      }

      // _bd.Usuario.Add(usuario);
      // await _bd.SaveChangesAsync();
      // usuario.Password = passwordEncriptada;
      return new UsuarioDatosDto();
    }

    // ya no es necesario ya que identitiy se encarga del encriptado
    // public static string ObtenerMD5(string valor)
    // {
    //   MD5CryptoServiceProvider x = new MD5CryptoServiceProvider();
    //   byte[] data = System.Text.Encoding.UTF8.GetBytes(valor);
    //   data = x.ComputeHash(data);
    //   string resp = "";
    //   for (int i = 0; i < data.Length; i++)
    //     resp += data[i].ToString("x2").ToLower();
    //   return resp;
    // }
  }
}