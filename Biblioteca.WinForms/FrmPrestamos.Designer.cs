namespace Biblioteca.WinForms;

partial class FrmPrestamos
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.lblLibro = new System.Windows.Forms.Label();
        this.cboLibro = new System.Windows.Forms.ComboBox();
        this.lblEstudiante = new System.Windows.Forms.Label();
        this.cboEstudiante = new System.Windows.Forms.ComboBox();
        this.lblLimite = new System.Windows.Forms.Label();
        this.dtpLimite = new System.Windows.Forms.DateTimePicker();
        this.btnPrestar = new System.Windows.Forms.Button();
        this.lblMatricula = new System.Windows.Forms.Label();
        this.txtMatricula = new System.Windows.Forms.TextBox();
        this.lblNombre = new System.Windows.Forms.Label();
        this.txtNombre = new System.Windows.Forms.TextBox();
        this.btnEstudiante = new System.Windows.Forms.Button();
        this.dgvPrestamos = new System.Windows.Forms.DataGridView();
        this.chkHistorial = new System.Windows.Forms.CheckBox();
        this.btnDevolver = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)this.dgvPrestamos).BeginInit();
        this.SuspendLayout();
        // lblLibro
        this.lblLibro.Name = "lblLibro";
        this.lblLibro.Location = new System.Drawing.Point(12, 18);
        this.lblLibro.Size = new System.Drawing.Size(90, 23);
        this.lblLibro.TabIndex = 0;
        this.lblLibro.Text = "Libro:";
        // cboLibro
        this.cboLibro.Name = "cboLibro";
        this.cboLibro.Location = new System.Drawing.Point(105, 15);
        this.cboLibro.Size = new System.Drawing.Size(300, 23);
        this.cboLibro.TabIndex = 1;
        this.cboLibro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        // lblEstudiante
        this.lblEstudiante.Name = "lblEstudiante";
        this.lblEstudiante.Location = new System.Drawing.Point(12, 53);
        this.lblEstudiante.Size = new System.Drawing.Size(90, 23);
        this.lblEstudiante.TabIndex = 2;
        this.lblEstudiante.Text = "Estudiante:";
        // cboEstudiante
        this.cboEstudiante.Name = "cboEstudiante";
        this.cboEstudiante.Location = new System.Drawing.Point(105, 50);
        this.cboEstudiante.Size = new System.Drawing.Size(300, 23);
        this.cboEstudiante.TabIndex = 3;
        this.cboEstudiante.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        // lblLimite
        this.lblLimite.Name = "lblLimite";
        this.lblLimite.Location = new System.Drawing.Point(12, 88);
        this.lblLimite.Size = new System.Drawing.Size(90, 23);
        this.lblLimite.TabIndex = 4;
        this.lblLimite.Text = "Fecha limite:";
        // dtpLimite
        this.dtpLimite.Name = "dtpLimite";
        this.dtpLimite.Location = new System.Drawing.Point(105, 85);
        this.dtpLimite.Size = new System.Drawing.Size(140, 23);
        this.dtpLimite.TabIndex = 5;
        this.dtpLimite.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        // btnPrestar
        this.btnPrestar.Name = "btnPrestar";
        this.btnPrestar.Location = new System.Drawing.Point(295, 81);
        this.btnPrestar.Size = new System.Drawing.Size(110, 30);
        this.btnPrestar.TabIndex = 6;
        this.btnPrestar.Text = "Prestar";
        this.btnPrestar.Click += new System.EventHandler(this.btnPrestar_Click);
        // lblMatricula
        this.lblMatricula.Name = "lblMatricula";
        this.lblMatricula.Location = new System.Drawing.Point(480, 18);
        this.lblMatricula.Size = new System.Drawing.Size(90, 23);
        this.lblMatricula.TabIndex = 7;
        this.lblMatricula.Text = "Matricula:";
        // txtMatricula
        this.txtMatricula.Name = "txtMatricula";
        this.txtMatricula.Location = new System.Drawing.Point(580, 15);
        this.txtMatricula.Size = new System.Drawing.Size(220, 23);
        this.txtMatricula.TabIndex = 8;
        this.txtMatricula.MaxLength = 20;
        // lblNombre
        this.lblNombre.Name = "lblNombre";
        this.lblNombre.Location = new System.Drawing.Point(480, 53);
        this.lblNombre.Size = new System.Drawing.Size(90, 23);
        this.lblNombre.TabIndex = 9;
        this.lblNombre.Text = "Nombre:";
        // txtNombre
        this.txtNombre.Name = "txtNombre";
        this.txtNombre.Location = new System.Drawing.Point(580, 50);
        this.txtNombre.Size = new System.Drawing.Size(220, 23);
        this.txtNombre.TabIndex = 10;
        this.txtNombre.MaxLength = 100;
        // btnEstudiante
        this.btnEstudiante.Name = "btnEstudiante";
        this.btnEstudiante.Location = new System.Drawing.Point(650, 81);
        this.btnEstudiante.Size = new System.Drawing.Size(150, 30);
        this.btnEstudiante.TabIndex = 11;
        this.btnEstudiante.Text = "Registrar estudiante";
        this.btnEstudiante.Click += new System.EventHandler(this.btnEstudiante_Click);
        // dgvPrestamos
        this.dgvPrestamos.Name = "dgvPrestamos";
        this.dgvPrestamos.Location = new System.Drawing.Point(12, 125);
        this.dgvPrestamos.Size = new System.Drawing.Size(876, 360);
        this.dgvPrestamos.TabIndex = 12;
        this.dgvPrestamos.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.dgvPrestamos.AllowUserToAddRows = false;
        this.dgvPrestamos.AllowUserToDeleteRows = false;
        this.dgvPrestamos.ReadOnly = true;
        this.dgvPrestamos.MultiSelect = false;
        this.dgvPrestamos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvPrestamos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvPrestamos.RowHeadersVisible = false;
        // chkHistorial
        this.chkHistorial.Name = "chkHistorial";
        this.chkHistorial.Location = new System.Drawing.Point(12, 503);
        this.chkHistorial.Size = new System.Drawing.Size(160, 23);
        this.chkHistorial.TabIndex = 13;
        this.chkHistorial.Text = "Ver historial";
        this.chkHistorial.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this.chkHistorial.CheckedChanged += new System.EventHandler(this.chkHistorial_CheckedChanged);
        // btnDevolver
        this.btnDevolver.Name = "btnDevolver";
        this.btnDevolver.Location = new System.Drawing.Point(748, 498);
        this.btnDevolver.Size = new System.Drawing.Size(140, 30);
        this.btnDevolver.TabIndex = 14;
        this.btnDevolver.Text = "Registrar devolucion";
        this.btnDevolver.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        this.btnDevolver.Click += new System.EventHandler(this.btnDevolver_Click);
        // FrmPrestamos
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(900, 540);
        this.MinimumSize = new System.Drawing.Size(916, 579);
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Name = "FrmPrestamos";
        this.Text = "Prestamos";
        this.Controls.Add(this.lblLibro);
        this.Controls.Add(this.cboLibro);
        this.Controls.Add(this.lblEstudiante);
        this.Controls.Add(this.cboEstudiante);
        this.Controls.Add(this.lblLimite);
        this.Controls.Add(this.dtpLimite);
        this.Controls.Add(this.btnPrestar);
        this.Controls.Add(this.lblMatricula);
        this.Controls.Add(this.txtMatricula);
        this.Controls.Add(this.lblNombre);
        this.Controls.Add(this.txtNombre);
        this.Controls.Add(this.btnEstudiante);
        this.Controls.Add(this.dgvPrestamos);
        this.Controls.Add(this.chkHistorial);
        this.Controls.Add(this.btnDevolver);
        this.Load += new System.EventHandler(this.FrmPrestamos_Load);
        ((System.ComponentModel.ISupportInitialize)this.dgvPrestamos).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Label lblLibro;
    private System.Windows.Forms.ComboBox cboLibro;
    private System.Windows.Forms.Label lblEstudiante;
    private System.Windows.Forms.ComboBox cboEstudiante;
    private System.Windows.Forms.Label lblLimite;
    private System.Windows.Forms.DateTimePicker dtpLimite;
    private System.Windows.Forms.Button btnPrestar;
    private System.Windows.Forms.Label lblMatricula;
    private System.Windows.Forms.TextBox txtMatricula;
    private System.Windows.Forms.Label lblNombre;
    private System.Windows.Forms.TextBox txtNombre;
    private System.Windows.Forms.Button btnEstudiante;
    private System.Windows.Forms.DataGridView dgvPrestamos;
    private System.Windows.Forms.CheckBox chkHistorial;
    private System.Windows.Forms.Button btnDevolver;
}
