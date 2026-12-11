using Biblioteca.Entidades;

namespace Biblioteca.WinForms;

public partial class FrmPrestamos : Form
{
    public FrmPrestamos()
    {
        InitializeComponent();
        dtpLimite.MinDate = DateTime.Today;
        dtpLimite.Value = DateTime.Today.AddDays(7);
    }

    private async void FrmPrestamos_Load(object? sender, EventArgs e) => await Cargar();

    private Task<bool> Cargar() => Ui.Intentar(async () =>
    {
        cboLibro.DisplayMember = "Titulo";
        cboLibro.ValueMember = "Id";
        cboLibro.DataSource = await ApiCliente.Listar<Libro>("libros?soloDisponibles=true");

        cboEstudiante.DisplayMember = "Nombre";
        cboEstudiante.ValueMember = "Id";
        cboEstudiante.DataSource = await ApiCliente.Listar<Estudiante>("estudiantes");

        bool soloActivos = !chkHistorial.Checked;
        dgvPrestamos.DataSource = await ApiCliente.Listar<Prestamo>($"prestamos?soloActivos={soloActivos}");
        foreach (var oculta in new[] { "LibroId", "EstudianteId" })
            if (dgvPrestamos.Columns[oculta] is { } columna) columna.Visible = false;
    });

    private async void btnPrestar_Click(object? sender, EventArgs e)
    {
        if (cboLibro.SelectedValue is not int libro || cboEstudiante.SelectedValue is not int estudiante)
        {
            MessageBox.Show("Seleccione un libro y un estudiante.");
            return;
        }
        var datos = new PrestamoSolicitud(libro, estudiante, dtpLimite.Value.Date);
        if (await Ui.Intentar(() => ApiCliente.Crear("prestamos", datos))) await Cargar();
    }

    private async void btnDevolver_Click(object? sender, EventArgs e)
    {
        if (dgvPrestamos.CurrentRow?.DataBoundItem is not Prestamo prestamo) return;
        if (prestamo.FechaDevolucion is not null)
        {
            MessageBox.Show("Ese prestamo ya fue devuelto.");
            return;
        }
        if (!Ui.Confirmar($"Registrar la devolucion de \"{prestamo.Libro}\"?")) return;
        await Ui.Intentar(() => ApiCliente.Actualizar($"prestamos/{prestamo.Id}/devolver", new { }));
        await Cargar();
    }

    private async void btnEstudiante_Click(object? sender, EventArgs e)
    {
        var datos = new EstudianteSolicitud(txtMatricula.Text, txtNombre.Text);
        if (!await Ui.Intentar(() => ApiCliente.Crear("estudiantes", datos))) return;
        txtMatricula.Clear();
        txtNombre.Clear();
        await Cargar();
    }

    private async void chkHistorial_CheckedChanged(object? sender, EventArgs e) => await Cargar();
}
