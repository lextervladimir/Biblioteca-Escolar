namespace Biblioteca.Entidades;

// Autores y categorias comparten la misma forma
public record ItemCatalogo(int Id, string Nombre);

public record Estudiante(int Id, string Matricula, string Nombre);

public record Libro(int Id, string Titulo, int AutorId, string Autor,
                    int CategoriaId, string Categoria, bool Disponible);

public record Prestamo(int Id, int LibroId, string Libro, int EstudianteId, string Estudiante,
                       DateTime FechaPrestamo, DateTime FechaLimite, DateTime? FechaDevolucion);

// Datos que envia el cliente
public record NombreSolicitud(string Nombre);
public record EstudianteSolicitud(string Matricula, string Nombre);
public record LibroSolicitud(string Titulo, int AutorId, int CategoriaId);
public record PrestamoSolicitud(int LibroId, int EstudianteId, DateTime FechaLimite);
