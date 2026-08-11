# Proyecto Final - CineStream CR

## Integrantes
- Jose David Montero Hernández
- Kristhel Brigitte Rodriguez Villalobos
- Daniel Gutierrez López
- Sofía Santamaría Portuguéz

## Repositorio
https://github.com/DaniGuti21/CineStreamCR.git

## Especificación básica del proyecto

### Arquitectura del proyecto
El proyecto está construido en **.NET 10** con una arquitectura en 3 capas, dentro de una única solución:

- **CineStreamCR.DAL** (Data Access Layer): contiene las entidades/modelos que representan las tablas de la base de datos, el `AppDbContext` de Entity Framework Core, y los repositorios (única capa que accede directamente a la base de datos).
- **CineStreamCR.BLL** (Business Logic Layer): contiene los servicios, que aplican las reglas de negocio (validaciones, cálculo de promedios, control de duplicados, etc.) antes de entregar los datos a la capa de presentación.
- **CineStreamCR** (proyecto web MVC): contiene los Controllers y las Views. Es la única capa de presentación del proyecto; consume la lógica de negocio siempre a través de los servicios de la capa BLL, nunca accede a la base de datos directamente.

### Librerías / paquetes NuGet utilizados
- Microsoft.EntityFrameworkCore
- Microsoft.EntityFrameworkCore.SqlServer
- Microsoft.EntityFrameworkCore.Design
- Microsoft.EntityFrameworkCore.Tools
- Microsoft.AspNetCore.Session (manejo de sesión para login)

### Principios SOLID aplicados y justificación

- **Single Responsibility Principle (SRP)**: cada clase tiene una única responsabilidad. Por ejemplo, `CalificacionRepository` solo accede a datos de calificaciones; `CalificacionService` solo aplica la regla de negocio de crear-o-actualizar una calificación; `CalificacionController` solo coordina la petición HTTP y delega el resto.

- **Open/Closed Principle (OCP)**: los repositorios y servicios están diseñados para poder extenderse con nuevos métodos (por ejemplo, se agregó `ObtenerPeliculasFiltradas` y `ObtenerAnterior`/`ObtenerSiguiente` a `PeliculaRepository` sin modificar los métodos existentes ya probados).

- **Liskov Substitution Principle (LSP)**: en los módulos que usan interfaces (WatchList y Calificaciones), cualquier clase que implemente `IWatchListRepository` o `ICalificacionRepository` puede sustituir a la implementación concreta sin romper el comportamiento esperado por quien la consume.

- **Interface Segregation Principle (ISP)**: se usan interfaces específicas por entidad y responsabilidad (`IWatchListRepository`, `ICalificacionRepository`, `IWatchListService`, `ICalificacionService`), en vez de una única interfaz genérica que mezclara operaciones de distintas entidades.

- **Dependency Inversion Principle (DIP)**: en los módulos de WatchList y Calificaciones, los servicios dependen de la abstracción (`IWatchListRepository`, `ICalificacionRepository`), no de la implementación concreta, inyectada vía `Program.cs`. Esto permite reemplazar la implementación real por una de pruebas (mock) sin modificar el servicio.

  *Nota de transparencia: no todos los módulos del proyecto aplican interfaces de forma consistente, ya que el trabajo se dividió por funcionalidad entre los integrantes. Los módulos de WatchList y Calificaciones (desarrollados por David) sí implementan DIP e ISP completos; otros módulos del proyecto, desarrollados en una etapa anterior, inyectan las clases concretas directamente. Se identificó esto como una lección de coordinación de arquitectura para futuros proyectos en equipo.*

### Patrones de diseño utilizados y en qué parte del código

- **Repository Pattern**: usado en toda la capa `CineStreamCR.DAL/Repositories`, para abstraer el acceso a datos de Entity Framework detrás de una interfaz clara (ej. `IProductoRepositorio`, `IWatchListRepository`, `ICalificacionRepository`).

- **DTO (Data Transfer Object)**: usado en `MiniReproductorDto` y `ResultadoPaginado<T>`, para transportar solo los datos necesarios a la vista sin exponer directamente las entidades de base de datos.

- **ViewModel Pattern**: usado en `LoginViewModel`, `RegistroViewModel`, `PeliculaViewModel`, `ReproductorViewModel` y `PaginacionViewModel`, para separar lo que cada formulario/vista necesita de lo que la base de datos almacena.

- **Partial Views (composición de vistas)**: usado en `_FormularioCalificacion.cshtml`, `_MiniReproductor.cshtml`, `_Toasts.cshtml`, `_Spinner.cshtml` y `_Paginacion.cshtml`, para reutilizar la misma UI en distintas pantallas sin duplicar código.

### Decisiones de diseño de base de datos
La base de datos (`CineStreamCRDB`) se implementó en **SQL Server**, gestionada con migraciones de Entity Framework Core. Tablas principales:

- **Usuarios**: autenticación y rol (`Cliente` / `Administrador`), controla el acceso a las secciones administrativas.
- **Peliculas**: catálogo principal, relacionada con `Directores` (uno a muchos).
- **Directores / Actores**: perfiles independientes, cada uno con su propia biografía y datos personales.
- **ActorPeliculas**: tabla intermedia para la relación muchos-a-muchos entre actores y películas; incluye el campo `Personaje`, dato que no pertenece exclusivamente a ninguna de las 2 tablas principales.
- **PeliculaGeneros**: tabla intermedia para la relación muchos-a-muchos entre películas y géneros.
- **WatchLists / WatchListPeliculas**: se decidió permitir que un usuario tenga **varias** WatchLists (no una única lista fija), por lo que existe una relación uno-a-muchos entre `Usuario` y `WatchList`, y una relación muchos-a-muchos entre `WatchList` y `Pelicula` resuelta con la tabla intermedia `WatchListPeliculas`.
- **Calificaciones**: relación muchos-a-muchos "resuelta con atributos" entre `Usuario` y `Pelicula` (cada combinación usuario-película tiene una única calificación); la restricción de unicidad se controla a nivel de la capa de servicio (`CalificacionService`), no mediante una constraint de base de datos.

**Nota de seguridad conocida:** las contraseñas de los usuarios se almacenan actualmente en texto plano, sin hashing. Fue una decisión consciente para priorizar la completitud funcional; en un entorno de producción real debería implementarse hashing (por ejemplo, BCrypt o ASP.NET Core Identity).

## Cómo correr el proyecto

1. Clonar el repositorio.
2. Configurar la cadena de conexión en `CineStreamCR/appsettings.json` apuntando a una instancia de SQL Server propia.
3. Desde la Consola del Administrador de paquetes de Visual Studio:
   ```
   Update-Database -Project CineStreamCR.DAL -StartupProject CineStreamCR
   ```
4. Ejecutar el proyecto `CineStreamCR` (recomendado con Ctrl+F5, iniciar sin depurar).
5. Registrar un usuario nuevo desde la pantalla de Login, o insertar uno manualmente en la tabla `Usuarios` (rol `Administrador` para acceder al panel de administración).
