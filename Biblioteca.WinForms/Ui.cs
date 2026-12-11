using Biblioteca.Entidades;

namespace Biblioteca.WinForms;

public static class Ui
{
    // Ejecuta una accion y muestra cualquier error al usuario
    public static async Task<bool> Intentar(Func<Task> accion)
    {
        try
        {
            await accion();
            return true;
        }
        catch (ReglaNegocioException ex)
        {
            MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (HttpRequestException)
        {
            MessageBox.Show("No se pudo conectar con la API. Verifique que Biblioteca.Api este en ejecucion.",
                            "Sin conexion", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (TaskCanceledException)
        {
            MessageBox.Show("La API tardo demasiado en responder.", "Sin respuesta",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return false;
    }

    public static bool Confirmar(string pregunta) =>
        MessageBox.Show(pregunta, "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
}
