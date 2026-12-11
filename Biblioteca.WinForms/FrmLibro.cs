using Biblioteca.Entidades;

namespace Biblioteca.WinForms;

public partial class FrmLibro : Form
{
    private readonly Libro? libro;   // null = libro nuevo

    public FrmLibro(Libro? libro)
    {
        InitializeComponent();
        this.libro = libro;
        Text = libro is null ? "Agregar libro" : "Modificar libro";
    }

    private async void FrmLibro_Load(object? sender, EventArgs e)
    {
        btnGuardar.Enabled = false;
        btnGuardar.Enabled = await Ui.Intentar(async () =>
        {
            cboAutor.DisplayMember = "Nombre";
            cboAutor.ValueMember = "Id";
            cboAutor.DataSource = await ApiCliente.Listar<ItemCatalogo>("autores");

            cboCategoria.DisplayMember = "Nombre";
            cboCategoria.ValueMember = "Id";
            cboCategoria.DataSource = await ApiCliente.Listar<ItemCatalogo>("categorias");

            if (libro is not null)
            {
                txtTitulo.Text = libro.Titulo;
                cboAutor.SelectedValue = libro.AutorId;
                cboCategoria.SelectedValue = libro.CategoriaId;
            }
        });
    }

    private async void btnGuardar_Click(object? sender, EventArgs e)
    {
        var datos = new LibroSolicitud(txtTitulo.Text,
                                       cboAutor.SelectedValue is int a ? a : 0,
                                       cboCategoria.SelectedValue is int c ? c : 0);

        bool guardado = await Ui.Intentar(() => libro is null
            ? ApiCliente.Crear("libros", datos)
            : ApiCliente.Actualizar($"libros/{libro.Id}", datos));

        if (guardado) DialogResult = DialogResult.OK;
    }
}
