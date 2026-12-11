using Biblioteca.Entidades;
using Microsoft.Data.SqlClient;

namespace Biblioteca.Datos;

public class LibroRepositorio(string cadena) : BaseSql(cadena), ILibroRepositorio
{
    private const string Seleccion = """
        SELECT * FROM (
            SELECT l.Id, l.Titulo, l.AutorId, a.Nombre AS Autor, l.CategoriaId, c.Nombre AS Categoria,
                   CAST(CASE WHEN EXISTS (SELECT 1 FROM dbo.Prestamos p
                                          WHERE p.LibroId = l.Id AND p.FechaDevolucion IS NULL)
                             THEN 0 ELSE 1 END AS BIT) AS Disponible
            FROM dbo.Libros l
            JOIN dbo.Autores a ON a.Id = l.AutorId
            JOIN dbo.Categorias c ON c.Id = l.CategoriaId
        ) AS v
        """;

    private static Libro Mapear(SqlDataReader r) =>
        new(r.GetInt32(0), r.GetString(1), r.GetInt32(2), r.GetString(3),
            r.GetInt32(4), r.GetString(5), r.GetBoolean(6));

    public List<Libro> Buscar(string campo, string texto, bool soloDisponibles)
    {
        string columna = campo switch { "autor" => "Autor", "categoria" => "Categoria", _ => "Titulo" };
        string sql = Seleccion + $"""

            WHERE (@texto = N'' OR CHARINDEX(@texto, v.{columna}) > 0)
              AND (@solo = 0 OR v.Disponible = 1)
            ORDER BY v.Titulo
            """;
        return Consultar(sql, Mapear, ("@texto", texto), ("@solo", soloDisponibles));
    }

    public Libro? Obtener(int id) =>
        Consultar(Seleccion + " WHERE v.Id = @id", Mapear, ("@id", id)).FirstOrDefault();

    public int Insertar(LibroSolicitud l) =>
        Ejecutar("""
            INSERT INTO dbo.Libros (Titulo, AutorId, CategoriaId) VALUES (@titulo, @autor, @categoria);
            SELECT SCOPE_IDENTITY();
            """, ("@titulo", l.Titulo), ("@autor", l.AutorId), ("@categoria", l.CategoriaId));

    public void Actualizar(int id, LibroSolicitud l) =>
        Ejecutar("UPDATE dbo.Libros SET Titulo = @titulo, AutorId = @autor, CategoriaId = @categoria WHERE Id = @id",
                 ("@titulo", l.Titulo), ("@autor", l.AutorId), ("@categoria", l.CategoriaId), ("@id", id));

    public void Eliminar(int id) => Ejecutar("DELETE FROM dbo.Libros WHERE Id = @id", ("@id", id));
}
