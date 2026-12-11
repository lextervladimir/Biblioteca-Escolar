using Biblioteca.Datos;
using Biblioteca.Entidades;

namespace Biblioteca.Negocio;

public class PrestamoServicio(IPrestamoRepositorio prestamos, ILibroRepositorio libros)
{
    private const int MaximoPorEstudiante = 3;

    public List<Estudiante> ListarEstudiantes() => prestamos.ListarEstudiantes();

    public int RegistrarEstudiante(EstudianteSolicitud s)
    {
        var matricula = Validar.Texto(s.Matricula, "matricula", 20);
        var nombre = Validar.Texto(s.Nombre, "nombre", 100);
        if (prestamos.ListarEstudiantes().Any(e => e.Matricula.Equals(matricula, StringComparison.OrdinalIgnoreCase)))
            throw new ReglaNegocioException("Ya existe un estudiante con esa matricula.");
        return prestamos.InsertarEstudiante(new EstudianteSolicitud(matricula, nombre));
    }

    public List<Prestamo> Listar(bool soloActivos) => prestamos.Listar(soloActivos);

    public int Prestar(PrestamoSolicitud s)
    {
        var libro = libros.Obtener(s.LibroId) ?? throw new NoEncontradoException("No existe ese libro.");
        if (!libro.Disponible) throw new ReglaNegocioException("El libro ya esta prestado.");

        if (!prestamos.ListarEstudiantes().Any(e => e.Id == s.EstudianteId))
            throw new NoEncontradoException("No existe ese estudiante.");

        if (s.FechaLimite.Date < DateTime.Today)
            throw new ReglaNegocioException("La fecha limite no puede ser anterior a hoy.");

        var activos = prestamos.Listar(true).Where(p => p.EstudianteId == s.EstudianteId).ToList();
        if (activos.Count >= MaximoPorEstudiante)
            throw new ReglaNegocioException($"El estudiante ya tiene {MaximoPorEstudiante} libros prestados.");
        if (activos.Any(p => p.FechaLimite.Date < DateTime.Today))
            throw new ReglaNegocioException("El estudiante tiene un prestamo vencido.");

        return prestamos.Insertar(s, DateTime.Today);
    }

    public void Devolver(int id)
    {
        if (!prestamos.Listar(true).Any(p => p.Id == id))
            throw new NoEncontradoException("No hay un prestamo activo con ese ID.");
        prestamos.Devolver(id, DateTime.Today);
    }
}
