# 🎬 Películas API

API RESTful desarrollada en **.NET 8 Web API** que gestiona información sobre categorías, películas y usuarios.  
Incluye autenticación JWT, versionado de endpoints, y un panel de documentación interactivo mediante **Swagger UI**.
![alt text](/README%20images/image1.png)
![alt text](/README%20images/image2.png)

---

## 🚀 Objetivo del Proyecto

El objetivo principal es **diseñar y publicar una API moderna y escalable** que:

- Permita realizar operaciones CRUD sobre entidades del dominio de películas.  
- Implemente **buenas prácticas de arquitectura** (Repository Pattern, DTOs, AutoMapper).  
- Aplique mecanismos de **seguridad** mediante autenticación **JWT**.  
- Soporte **versionamiento de API** para facilitar la evolución del sistema.  
- Implemente **caché de respuestas**, mejorando el rendimiento y la experiencia del cliente.  
- Sea **publicable en la nube** (por ejemplo, en Vercel o Azure) y conecte con una base de datos **Supabase (PostgreSQL)**.

---

## 🧰 Tecnologías Utilizadas

| Categoría | Tecnología |
|------------|-------------|
| **Lenguaje / Framework** | [.NET 8](https://dotnet.microsoft.com/) – ASP.NET Core Web API |
| **Base de Datos** | [SQL Server](https://www.microsoft.com/sql-server) / [Supabase (PostgreSQL)](https://supabase.com/) |
| **ORM** | [Entity Framework Core](https://learn.microsoft.com/ef/core/) |
| **Mapeo de Objetos** | [AutoMapper](https://automapper.org/) |
| **Autenticación** | [JWT Bearer](https://jwt.io/) |
| **Documentación** | [Swagger / Swashbuckle](https://swagger.io/tools/swagger-ui/) |
| **Versionado de API** | [Asp.Versioning](https://github.com/dotnet/aspnet-api-versioning) |
| **Cacheo de Respuestas** | `AddResponseCaching()` |
| **Contenedor / Deploy** | [Vercel](https://vercel.com/) |
| **Repositorio y CI/CD** | [GitHub](https://github.com/) |

---

## 🏗️ Arquitectura del Proyecto

El proyecto sigue una arquitectura limpia y modular, con las siguientes capas principales:


---

## 🔐 Seguridad y Autenticación

La API utiliza **JSON Web Tokens (JWT)** para proteger los endpoints privados.  
En el panel de Swagger, podés autenticarte agregando el token en la sección *Authorize*:


---

## ⚙️ Comandos utilizados durante el desarrollo

### Creacion del proyecto
```bash
dotnet new webapi -n API_Curso.VSCode.webapi -controllers     
```

### Agregado de paquetes para el proyecto
```bash
dotnet add package <PAQUETE>
```

### Crear migracion para la base de datos
```bash
dotnet ef add migration <NOMBRE MIGRACION>
```

### Aplicacion de la migracion en la base de datos
```bash
dotnet ef database update
```

### Ejecucion de la aplicacion
```bash
dotnet run
```
