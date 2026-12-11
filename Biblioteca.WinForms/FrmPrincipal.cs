using Biblioteca.Entidades;

namespace Biblioteca.WinForms;

public partial class FrmPrincipal : Form
{
    public FrmPrincipal()
    {
        InitializeComponent();
        cboCampo.SelectedIndex = 0;
    }

    private async void FrmPrincipal_Load(object? sender, EventArgs e) => await Cargar();

    private async Task Cargar()
    {
        string campo = cboCampo.SelectedIndex switch { 1 => "autor", 2 => "categoria", _ => "titulo" };
        string ruta = $"libros?campo={campo}&texto={Uri.EscapeDataString(txtBuscar.Text)}" +
                      $"&soloDisponibles={chkDisponibles.Checked}";

        await Ui.Intentar(async () =>
        {
            dgvLibros.DataSource = await ApiCliente.Listar<Libro>(ruta);
            foreach (var oculta in new[] { "AutorId", "CategoriaId" })
                if (dgvLibros.Columns[oculta] is { } columna) columna.Visible = false;
        });
    }

    private Libro? Seleccionado() => dgvLibros.CurrentRow?.DataBoundItem as Libro;

    private async void btnBuscar_Click(object? sender, EventArgs e) => await Cargar();

    private async void btnAgregar_Click(object? sender, EventArgs e)
    {
        using var formulario = new FrmLibro(null);
        if (formulario.ShowDialog(this) == DialogResult.OK) await Cargar();
    }

    private async void btnModificar_Click(object? sender, EventArgs e)
    {
        if (Seleccionado() is not { } libro) return;
        using var formulario = new FrmLibro(libro);
        if (formulario.ShowDialog(this) == DialogResult.OK) await Cargar();
    }

    private async void btnEliminar_Click(object? sender, EventArgs e)
    {
        if (Seleccionado() is not { } libro) return;
        if (!Ui.Confirmar($"Seguro que deseas eliminar \"{libro.Titulo}\"?")) return;
        await Ui.Intentar(() => ApiCliente.Eliminar($"libros/{libro.Id}"));
        await Cargar();
    }

    private void btnAutores_Click(object? sender, EventArgs e)
    {
        using var formulario = new FrmCatalogo("Autores", "autores");
        formulario.ShowDialog(this);
    }

    private void btnCategorias_Click(object? sender, EventArgs e)
    {
        using var formulario = new FrmCatalogo("Categorias", "categorias");
        formulario.ShowDialog(this);
    }

    private async void btnPrestamos_Click(object? sender, EventArgs e)
    {
        using var formulario = new FrmPrestamos();
        formulario.ShowDialog(this);
        await Cargar();
    }
}
