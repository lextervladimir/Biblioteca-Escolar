using Biblioteca.Datos;
using Biblioteca.Entidades;

namespace Biblioteca.Negocio;

public class LibroServicio(ILibroRepositorio libros, ICatalogoRepositorio catalogos, IPrestamoRepositorio prestamos)
{
    public List<Libro> Buscar(string? campo, string? texto, bool soloDisponibles) =>
        libros.Buscar((campo ?? "titulo").ToLower(), (texto ?? "").Trim(), soloDisponibles);

    public int Agregar(LibroSolicitud solicitud) => libros.Insertar(Revisar(solicitud));

    public void Modificar(int id, LibroSolicitud solicitud)
    {
        Existente(id);
        libros.Actualizar(id, Revisar(solicitud));
    }

    public void Eliminar(int id)
    {
        Existente(id);
        // Se conserva el historial: un libro que fue prestado no se borra
        if (prestamos.Listar(false).Any(p => p.LibroId == id))
            throw new ReglaNegocioException("No se puede eliminar un libro que tiene prestamos registrados.");
        libros.Eliminar(id);
    }

    private Libro Existente(int id) =>
        libros.Obtener(id) ?? throw new NoEncontradoException("No existe un libro con ese ID.");

    private LibroSolicitud Revisar(LibroSolicitud s)
    {
        var titulo = Validar.Texto(s.Titulo, "titulo", 200);
        if (!catalogos.Listar(Catalogo.Autores).Any(a => a.Id == s.AutorId))
            throw new ReglaNegocioException("Seleccione un autor valido.");
        if (!catalogos.Listar(Catalogo.Categorias).Any(c => c.Id == s.CategoriaId))
            throw new ReglaNegocioException("Seleccione una categoria valida.");
        return s with { Titulo = titulo };
    }
}
