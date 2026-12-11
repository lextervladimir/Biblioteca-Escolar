using Biblioteca.Entidades;

namespace Biblioteca.WinForms;

// Un mismo formulario sirve para autores y categorias
public partial class FrmCatalogo : Form
{
    private readonly string ruta;

    public FrmCatalogo(string titulo, string ruta)
    {
        InitializeComponent();
        Text = titulo;
        this.ruta = ruta;
    }

    private async void FrmCatalogo_Load(object? sender, EventArgs e) => await Cargar();

    private Task<bool> Cargar() => Ui.Intentar(async () =>
    {
        lstElementos.DisplayMember = "Nombre";
        lstElementos.DataSource = await ApiCliente.Listar<ItemCatalogo>(ruta);
    });

    private async void btnRegistrar_Click(object? sender, EventArgs e)
    {
        if (!await Ui.Intentar(() => ApiCliente.Crear(ruta, new NombreSolicitud(txtNombre.Text)))) return;
        txtNombre.Clear();
        await Cargar();
    }
}
