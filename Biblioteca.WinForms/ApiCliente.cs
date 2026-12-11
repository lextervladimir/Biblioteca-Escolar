using System.Net.Http.Json;
using System.Text.Json;
using Biblioteca.Entidades;

namespace Biblioteca.WinForms;

// El cliente nunca toca la base de datos: todo pasa por la API (HTTP + JSON)
public static class ApiCliente
{
    private static readonly HttpClient http = new() { BaseAddress = new Uri(LeerUrl()) };

    private static string LeerUrl()
    {
        var ruta = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        using var json = JsonDocument.Parse(File.ReadAllText(ruta));
        return json.RootElement.GetProperty("UrlApi").GetString()!;
    }

    public static async Task<List<T>> Listar<T>(string ruta)
    {
        using var respuesta = await http.GetAsync(ruta);
        await Revisar(respuesta);
        return await respuesta.Content.ReadFromJsonAsync<List<T>>() ?? [];
    }

    public static async Task Crear<T>(string ruta, T datos)
    {
        using var respuesta = await http.PostAsJsonAsync(ruta, datos);
        await Revisar(respuesta);
    }

    public static async Task Actualizar<T>(string ruta, T datos)
    {
        using var respuesta = await http.PutAsJsonAsync(ruta, datos);
        await Revisar(respuesta);
    }

    public static async Task Eliminar(string ruta)
    {
        using var respuesta = await http.DeleteAsync(ruta);
        await Revisar(respuesta);
    }

    private static async Task Revisar(HttpResponseMessage respuesta)
    {
        if (respuesta.IsSuccessStatusCode) return;

        string mensaje = $"Error {(int)respuesta.StatusCode} al comunicarse con la API.";
        try
        {
            var error = await respuesta.Content.ReadFromJsonAsync<ErrorApi>();
            if (!string.IsNullOrEmpty(error?.Mensaje)) mensaje = error.Mensaje;
        }
        catch (JsonException) { }
        throw new ReglaNegocioException(mensaje);
    }

    private record ErrorApi(string Mensaje);
}
