using System.Security.Cryptography;
using System.Text;
using API_Curso.VSCode.webapi.Data;
using API_Curso.VSCode.webapi.Modelos;
using API_Curso.VSCode.webapi.PeliculasMappers;
using API_Curso.VSCode.webapi.Repositorio;
using API_Curso.VSCode.webapi.Repositorio.IRepositorio;
using Asp.Versioning;
using Asp.Versioning.Conventions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(opciones => opciones.UseNpgsql(builder.Configuration.GetConnectionString("ConexionSQL")));

// soporte para autenticacion con .net identity
builder.Services.AddIdentity<AppUsuario, IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>();

// soporte de cache
builder.Services.AddResponseCaching();

// add automapper
builder.Services.AddAutoMapper(typeof(PeliculasMapper));

var key = builder.Configuration.GetValue<string>("ApiSettings:ClaveSecreta");

builder.Services.AddControllers(option =>
{
  // cache profile, configuracion global de cache});
  option.CacheProfiles.Add("PorDefecto20Segundos", new CacheProfile() { Duration = 20 });
});

// CORS
builder.Services.AddCors(p => p.AddPolicy("PoliticaCORS", build =>
{
  build.WithOrigins("http://localhost:3222").AllowAnyMethod().AllowAnyHeader();
}));

// Swagger / OpenAPI configuration
builder.Services.AddEndpointsApiExplorer(); // Necesario para descubrir los endpoints
builder.Services.AddSwaggerGen(options =>
{
  options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
  {
    Description =
      "Autenticacion JWT usando el esquema Bearer. \r\n\r\n " +
      "Ingresa la palabra 'Bearer' seguida de un [espacio] y despues su token en el campo de abajo \r\n\r\n" +
      "Ejemplo: \"Bearer tkdknkdllskd\"",
    Name = "Authorization",
    In = ParameterLocation.Header,
    Scheme = "bearer"
  });
  options.AddSecurityRequirement(new OpenApiSecurityRequirement()
  {
    {
      new OpenApiSecurityScheme
      {
        Reference = new OpenApiReference
        {
          Type = ReferenceType.SecurityScheme,
          Id = "Bearer"
        },
        Scheme = "oauth2",
        Name = "Bearer",
        In = ParameterLocation.Header
      },
      new List<string>()
    }
  });
  options.SwaggerDoc("v1", new OpenApiInfo
  {
    Version = "v1",
    Title = "PeliculaApiV1",
    Description = "Api de peliculas",
    TermsOfService = new Uri("https://render2web.com/promociones"),
    Contact = new OpenApiContact
    {
      Name = "render2web",
      Url = new Uri("https://render2web.com/promociones")
    },
    License = new OpenApiLicense
    {
      Name = "render2web",
      Url = new Uri("https://render2web.com/promociones")
    },
  });
  options.SwaggerDoc("v2", new OpenApiInfo
  {
    Version = "v2",
    Title = "PeliculaApiV2",
    Description = "Api de peliculas",
    TermsOfService = new Uri("https://render2web.com/promociones"),
    Contact = new OpenApiContact
    {
      Name = "render2web",
      Url = new Uri("https://render2web.com/promociones")
    },
    License = new OpenApiLicense
    {
      Name = "render2web",
      Url = new Uri("https://render2web.com/promociones")
    },
  });
});           // Agrega el generador Swagger UI
builder.Services.AddOpenApi();              // Genera el documento OpenAPI nativo

// añado los repositorios
builder.Services.AddScoped<ICategoriaRepositorio, CategoriaRepositorio>();
builder.Services.AddScoped<IPeliculaRepositorio, PeliculaRepositorio>();
builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();

// add automapper
builder.Services.AddAutoMapper(typeof(PeliculasMapper));

// configuracion de autenticacion
builder.Services.AddAuthentication(
    x =>
    {
      x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
      x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    }
).AddJwtBearer(x =>
{
  x.RequireHttpsMetadata = false;
  x.SaveToken = true;
  x.TokenValidationParameters = new TokenValidationParameters
  {
    ValidateIssuerSigningKey = true,
    IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(key)),
    ValidateIssuer = false,
    ValidateAudience = false
  };
});

// soporte para versionamiento
builder.Services.AddApiVersioning(opt =>
{
  opt.DefaultApiVersion = new ApiVersion(1, 0);
  opt.AssumeDefaultVersionWhenUnspecified = true;
  opt.ReportApiVersions = true;
  // opt.ApiVersionReader = new HeaderApiVersionReader("api-version");
}).AddMvc(opt =>
{
  opt.Conventions.Add(new VersionByNamespaceConvention());
}).AddApiExplorer(opt =>
{
  opt.GroupNameFormat = "'v'VVV";
  opt.SubstituteApiVersionInUrl = true;
  // opt.DefaultApiVersion = new ApiVersion(1, 0);
  // opt.AssumeDefaultVersionWhenUnspecified = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
// if (app.Environment.IsDevelopment())
// {
//   // Rutas OpenAPI y Swagger UI disponibles solo en desarrollo
//   app.MapOpenApi(); // -> /openapi/v1.json

//   app.UseSwagger(); // -> /swagger/v1/swagger.json
//   app.UseSwaggerUI(options =>
//   {
//     options.SwaggerEndpoint("/swagger/v1/swagger.json", "Mi API ASP.NET v1");
//     options.SwaggerEndpoint("/swagger/v2/swagger.json", "Mi API ASP.NET v2");
//     options.RoutePrefix = "swagger"; // hace que Swagger UI esté en /swagger
//   });
// }

// Rutas OpenAPI y Swagger UI disponibles solo en desarrollo
app.MapOpenApi(); // -> /openapi/v1.json

app.UseSwagger(); // -> /swagger/v1/swagger.json
app.UseSwaggerUI(options =>
{
  options.SwaggerEndpoint("/swagger/v1/swagger.json", "Mi API ASP.NET v1");
  options.SwaggerEndpoint("/swagger/v2/swagger.json", "Mi API ASP.NET v2");
  options.RoutePrefix = "swagger"; // hace que Swagger UI esté en /swagger
});

// soporte para archivos estaticos como imagenes
app.UseStaticFiles();

// autenticacion
app.UseAuthentication();

app.UseHttpsRedirection();
app.UseAuthorization();

// cache
app.UseResponseCaching();

app.MapControllers();

// CORS
app.UseCors("PoliticaCORS");


using (var scope = app.Services.CreateScope())
{
  var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
  Console.WriteLine($"Base de datos: {db.Database.GetDbConnection().Database}");
  Console.WriteLine($"Servidor: {db.Database.GetDbConnection().DataSource}");
}

app.Run();
