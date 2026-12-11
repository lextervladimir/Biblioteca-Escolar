using Biblioteca.Datos;
using Biblioteca.Entidades;

namespace Biblioteca.Negocio;

public static class Validar
{
    public static string Texto(string? valor, string campo, int maximo)
    {
        var limpio = (valor ?? "").Trim();
        if (limpio == "") throw new ReglaNegocioException($"El campo {campo} no puede estar vacio.");
        if (limpio.Length > maximo) throw new ReglaNegocioException($"El campo {campo} admite hasta {maximo} caracteres.");
        return limpio;
    }
}

public class CatalogoServicio(ICatalogoRepositorio repositorio)
{
    public List<ItemCatalogo> Listar(Catalogo catalogo) => repositorio.Listar(catalogo);

    public int Registrar(Catalogo catalogo, string? nombre)
    {
        var limpio = Validar.Texto(nombre, "nombre", 100);
        if (repositorio.Listar(catalogo).Any(x => x.Nombre.Equals(limpio, StringComparison.OrdinalIgnoreCase)))
            throw new ReglaNegocioException("Ese nombre ya esta registrado.");
        return repositorio.Insertar(catalogo, limpio);
    }
}
