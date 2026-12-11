using Biblioteca.Entidades;

namespace Biblioteca.Datos;

public class PrestamoRepositorio(string cadena) : BaseSql(cadena), IPrestamoRepositorio
{
    public List<Estudiante> ListarEstudiantes() =>
        Consultar("SELECT Id, Matricula, Nombre FROM dbo.Estudiantes ORDER BY Nombre",
                  r => new Estudiante(r.GetInt32(0), r.GetString(1), r.GetString(2)));

    public int InsertarEstudiante(EstudianteSolicitud e) =>
        Ejecutar("INSERT INTO dbo.Estudiantes (Matricula, Nombre) VALUES (@matricula, @nombre); SELECT SCOPE_IDENTITY();",
                 ("@matricula", e.Matricula), ("@nombre", e.Nombre));

    public List<Prestamo> Listar(bool soloActivos) =>
        Consultar("""
            SELECT p.Id, p.LibroId, l.Titulo, p.EstudianteId, e.Nombre,
                   p.FechaPrestamo, p.FechaLimite, p.FechaDevolucion
            FROM dbo.Prestamos p
            JOIN dbo.Libros l ON l.Id = p.LibroId
            JOIN dbo.Estudiantes e ON e.Id = p.EstudianteId
            WHERE @activos = 0 OR p.FechaDevolucion IS NULL
            ORDER BY p.FechaPrestamo DESC, p.Id DESC
            """,
            r => new Prestamo(r.GetInt32(0), r.GetInt32(1), r.GetString(2), r.GetInt32(3), r.GetString(4),
                              r.GetDateTime(5), r.GetDateTime(6), r.IsDBNull(7) ? null : r.GetDateTime(7)),
            ("@activos", soloActivos));

    public int Insertar(PrestamoSolicitud p, DateTime fechaPrestamo) =>
        Ejecutar("""
            INSERT INTO dbo.Prestamos (LibroId, EstudianteId, FechaPrestamo, FechaLimite)
            VALUES (@libro, @estudiante, @fecha, @limite);
            SELECT SCOPE_IDENTITY();
            """, ("@libro", p.LibroId), ("@estudiante", p.EstudianteId),
                 ("@fecha", fechaPrestamo.Date), ("@limite", p.FechaLimite.Date));

    public void Devolver(int id, DateTime fecha) =>
        Ejecutar("UPDATE dbo.Prestamos SET FechaDevolucion = @fecha WHERE Id = @id AND FechaDevolucion IS NULL",
                 ("@fecha", fecha.Date), ("@id", id));
}
