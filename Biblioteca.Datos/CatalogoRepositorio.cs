using Biblioteca.Entidades;

namespace Biblioteca.Datos;

public class CatalogoRepositorio(string cadena) : BaseSql(cadena), ICatalogoRepositorio
{
    // El nombre de la tabla sale del enum, nunca de texto escrito por el usuario
    private static string Tabla(Catalogo c) => c == Catalogo.Autores ? "dbo.Autores" : "dbo.Categorias";

    public List<ItemCatalogo> Listar(Catalogo catalogo) =>
        Consultar($"SELECT Id, Nombre FROM {Tabla(catalogo)} ORDER BY Nombre",
                  r => new ItemCatalogo(r.GetInt32(0), r.GetString(1)));

    public int Insertar(Catalogo catalogo, string nombre) =>
        Ejecutar($"INSERT INTO {Tabla(catalogo)} (Nombre) VALUES (@nombre); SELECT SCOPE_IDENTITY();",
                 ("@nombre", nombre));
}
