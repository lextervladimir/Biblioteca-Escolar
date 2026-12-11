using Biblioteca.Entidades;
using Microsoft.Data.SqlClient;

namespace Biblioteca.Datos;

// Codigo comun de conexion. Todas las consultas usan parametros.
public abstract class BaseSql(string cadenaConexion)
{
    protected List<T> Consultar<T>(string sql, Func<SqlDataReader, T> mapear,
                                   params (string Nombre, object Valor)[] parametros)
    {
        using var conexion = new SqlConnection(cadenaConexion);
        using var comando = Crear(conexion, sql, parametros);
        conexion.Open();
        using var lector = comando.ExecuteReader();

        var lista = new List<T>();
        while (lector.Read()) lista.Add(mapear(lector));
        return lista;
    }

    // Para INSERT con SELECT SCOPE_IDENTITY(), UPDATE y DELETE
    protected int Ejecutar(string sql, params (string Nombre, object Valor)[] parametros)
    {
        using var conexion = new SqlConnection(cadenaConexion);
        using var comando = Crear(conexion, sql, parametros);
        conexion.Open();
        try
        {
            var resultado = comando.ExecuteScalar();
            return resultado is null or DBNull ? 0 : Convert.ToInt32(resultado);
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new ReglaNegocioException("Ese registro ya existe o el libro ya esta prestado.");
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            throw new ReglaNegocioException("La operacion no se puede realizar porque hay datos relacionados.");
        }
    }

    private static SqlCommand Crear(SqlConnection conexion, string sql,
                                    (string Nombre, object Valor)[] parametros)
    {
        var comando = new SqlCommand(sql, conexion);
        foreach (var p in parametros) comando.Parameters.AddWithValue(p.Nombre, p.Valor);
        return comando;
    }
}
