using Biblioteca.Entidades;

namespace Biblioteca.Datos;

public enum Catalogo { Autores, Categorias }

public interface ICatalogoRepositorio
{
    List<ItemCatalogo> Listar(Catalogo catalogo);
    int Insertar(Catalogo catalogo, string nombre);
}

public interface ILibroRepositorio
{
    List<Libro> Buscar(string campo, string texto, bool soloDisponibles);
    Libro? Obtener(int id);
    int Insertar(LibroSolicitud libro);
    void Actualizar(int id, LibroSolicitud libro);
    void Eliminar(int id);
}

public interface IPrestamoRepositorio
{
    List<Estudiante> ListarEstudiantes();
    int InsertarEstudiante(EstudianteSolicitud estudiante);
    List<Prestamo> Listar(bool soloActivos);
    int Insertar(PrestamoSolicitud prestamo, DateTime fechaPrestamo);
    void Devolver(int id, DateTime fecha);
}
