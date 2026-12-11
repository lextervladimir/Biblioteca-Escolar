using Biblioteca.Datos;
using Biblioteca.Entidades;
using Biblioteca.Negocio;

var builder = WebApplication.CreateBuilder(args);

var cadena = builder.Configuration.GetConnectionString("Biblioteca")
    ?? throw new InvalidOperationException("Falta la cadena de conexion 'Biblioteca' en appsettings.json");

builder.Services.AddSingleton<ICatalogoRepositorio>(_ => new CatalogoRepositorio(cadena));
builder.Services.AddSingleton<ILibroRepositorio>(_ => new LibroRepositorio(cadena));
builder.Services.AddSingleton<IPrestamoRepositorio>(_ => new PrestamoRepositorio(cadena));
builder.Services.AddScoped<CatalogoServicio>();
builder.Services.AddScoped<LibroServicio>();
builder.Services.AddScoped<PrestamoServicio>();

var app = builder.Build();

// Convierte los errores en respuestas HTTP con un mensaje claro
app.Use(async (contexto, siguiente) =>
{
    try
    {
        await siguiente();
    }
    catch (Exception ex)
    {
        var (codigo, mensaje) = ex switch
        {
            ReglaNegocioException => (400, ex.Message),
            NoEncontradoException => (404, ex.Message),
            _ => (500, "Error en el servidor. Revise la consola de la API y la conexion a SQL Server.")
        };
        if (codigo == 500) app.Logger.LogError(ex, "Error no controlado");
        contexto.Response.StatusCode = codigo;
        await contexto.Response.WriteAsJsonAsync(new { mensaje });
    }
});

var api = app.MapGroup("/api");

api.MapGet("/autores", (CatalogoServicio s) => s.Listar(Catalogo.Autores));
api.MapPost("/autores", (NombreSolicitud x, CatalogoServicio s) => Results.Ok(s.Registrar(Catalogo.Autores, x.Nombre)));
api.MapGet("/categorias", (CatalogoServicio s) => s.Listar(Catalogo.Categorias));
api.MapPost("/categorias", (NombreSolicitud x, CatalogoServicio s) => Results.Ok(s.Registrar(Catalogo.Categorias, x.Nombre)));

api.MapGet("/libros", (string? campo, string? texto, bool? soloDisponibles, LibroServicio s) =>
    s.Buscar(campo, texto, soloDisponibles ?? false));
api.MapPost("/libros", (LibroSolicitud x, LibroServicio s) => Results.Ok(s.Agregar(x)));
api.MapPut("/libros/{id:int}", (int id, LibroSolicitud x, LibroServicio s) => { s.Modificar(id, x); return Results.NoContent(); });
api.MapDelete("/libros/{id:int}", (int id, LibroServicio s) => { s.Eliminar(id); return Results.NoContent(); });

api.MapGet("/estudiantes", (PrestamoServicio s) => s.ListarEstudiantes());
api.MapPost("/estudiantes", (EstudianteSolicitud x, PrestamoServicio s) => Results.Ok(s.RegistrarEstudiante(x)));

api.MapGet("/prestamos", (bool? soloActivos, PrestamoServicio s) => s.Listar(soloActivos ?? true));
api.MapPost("/prestamos", (PrestamoSolicitud x, PrestamoServicio s) => Results.Ok(s.Prestar(x)));
api.MapPut("/prestamos/{id:int}/devolver", (int id, PrestamoServicio s) => { s.Devolver(id); return Results.NoContent(); });

app.Run();
