namespace Biblioteca.WinForms;

partial class FrmPrincipal
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.lblBienvenida = new System.Windows.Forms.Label();
        this.lblBuscar = new System.Windows.Forms.Label();
        this.cboCampo = new System.Windows.Forms.ComboBox();
        this.txtBuscar = new System.Windows.Forms.TextBox();
        this.chkDisponibles = new System.Windows.Forms.CheckBox();
        this.btnBuscar = new System.Windows.Forms.Button();
        this.dgvLibros = new System.Windows.Forms.DataGridView();
        this.btnAgregar = new System.Windows.Forms.Button();
        this.btnModificar = new System.Windows.Forms.Button();
        this.btnEliminar = new System.Windows.Forms.Button();
        this.btnAutores = new System.Windows.Forms.Button();
        this.btnCategorias = new System.Windows.Forms.Button();
        this.btnPrestamos = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)this.dgvLibros).BeginInit();
        this.SuspendLayout();
        // lblBienvenida
        this.lblBienvenida.Name = "lblBienvenida";
        this.lblBienvenida.Location = new System.Drawing.Point(12, 10);
        this.lblBienvenida.Size = new System.Drawing.Size(876, 25);
        this.lblBienvenida.TabIndex = 0;
        this.lblBienvenida.Text = "Hola soy Lexter Vladimir, Bienvenidos a mi programa";
        // lblBuscar
        this.lblBuscar.Name = "lblBuscar";
        this.lblBuscar.Location = new System.Drawing.Point(12, 48);
        this.lblBuscar.Size = new System.Drawing.Size(75, 23);
        this.lblBuscar.TabIndex = 1;
        this.lblBuscar.Text = "Buscar por:";
        // cboCampo
        this.cboCampo.Name = "cboCampo";
        this.cboCampo.Location = new System.Drawing.Point(90, 45);
        this.cboCampo.Size = new System.Drawing.Size(110, 23);
        this.cboCampo.TabIndex = 2;
        this.cboCampo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboCampo.Items.AddRange(new object[] { "Titulo", "Autor", "Categoria" });
        // txtBuscar
        this.txtBuscar.Name = "txtBuscar";
        this.txtBuscar.Location = new System.Drawing.Point(210, 45);
        this.txtBuscar.Size = new System.Drawing.Size(280, 23);
        this.txtBuscar.TabIndex = 3;
        // chkDisponibles
        this.chkDisponibles.Name = "chkDisponibles";
        this.chkDisponibles.Location = new System.Drawing.Point(505, 45);
        this.chkDisponibles.Size = new System.Drawing.Size(140, 23);
        this.chkDisponibles.TabIndex = 4;
        this.chkDisponibles.Text = "Solo disponibles";
        // btnBuscar
        this.btnBuscar.Name = "btnBuscar";
        this.btnBuscar.Location = new System.Drawing.Point(655, 41);
        this.btnBuscar.Size = new System.Drawing.Size(110, 30);
        this.btnBuscar.TabIndex = 5;
        this.btnBuscar.Text = "Buscar";
        this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
        // dgvLibros
        this.dgvLibros.Name = "dgvLibros";
        this.dgvLibros.Location = new System.Drawing.Point(12, 80);
        this.dgvLibros.Size = new System.Drawing.Size(876, 385);
        this.dgvLibros.TabIndex = 6;
        this.dgvLibros.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.dgvLibros.AllowUserToAddRows = false;
        this.dgvLibros.AllowUserToDeleteRows = false;
        this.dgvLibros.ReadOnly = true;
        this.dgvLibros.MultiSelect = false;
        this.dgvLibros.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvLibros.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvLibros.RowHeadersVisible = false;
        // btnAgregar
        this.btnAgregar.Name = "btnAgregar";
        this.btnAgregar.Location = new System.Drawing.Point(12, 478);
        this.btnAgregar.Size = new System.Drawing.Size(110, 30);
        this.btnAgregar.TabIndex = 7;
        this.btnAgregar.Text = "Agregar";
        this.btnAgregar.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
        // btnModificar
        this.btnModificar.Name = "btnModificar";
        this.btnModificar.Location = new System.Drawing.Point(128, 478);
        this.btnModificar.Size = new System.Drawing.Size(110, 30);
        this.btnModificar.TabIndex = 8;
        this.btnModificar.Text = "Modificar";
        this.btnModificar.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
        // btnEliminar
        this.btnEliminar.Name = "btnEliminar";
        this.btnEliminar.Location = new System.Drawing.Point(244, 478);
        this.btnEliminar.Size = new System.Drawing.Size(110, 30);
        this.btnEliminar.TabIndex = 9;
        this.btnEliminar.Text = "Eliminar";
        this.btnEliminar.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
        // btnAutores
        this.btnAutores.Name = "btnAutores";
        this.btnAutores.Location = new System.Drawing.Point(546, 478);
        this.btnAutores.Size = new System.Drawing.Size(110, 30);
        this.btnAutores.TabIndex = 10;
        this.btnAutores.Text = "Autores";
        this.btnAutores.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        this.btnAutores.Click += new System.EventHandler(this.btnAutores_Click);
        // btnCategorias
        this.btnCategorias.Name = "btnCategorias";
        this.btnCategorias.Location = new System.Drawing.Point(662, 478);
        this.btnCategorias.Size = new System.Drawing.Size(110, 30);
        this.btnCategorias.TabIndex = 11;
        this.btnCategorias.Text = "Categorias";
        this.btnCategorias.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        this.btnCategorias.Click += new System.EventHandler(this.btnCategorias_Click);
        // btnPrestamos
        this.btnPrestamos.Name = "btnPrestamos";
        this.btnPrestamos.Location = new System.Drawing.Point(778, 478);
        this.btnPrestamos.Size = new System.Drawing.Size(110, 30);
        this.btnPrestamos.TabIndex = 12;
        this.btnPrestamos.Text = "Prestamos";
        this.btnPrestamos.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        this.btnPrestamos.Click += new System.EventHandler(this.btnPrestamos_Click);
        // FrmPrincipal
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(900, 520);
        this.MinimumSize = new System.Drawing.Size(916, 559);
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Name = "FrmPrincipal";
        this.Text = "Biblioteca Escolar";
        this.Controls.Add(this.lblBienvenida);
        this.Controls.Add(this.lblBuscar);
        this.Controls.Add(this.cboCampo);
        this.Controls.Add(this.txtBuscar);
        this.Controls.Add(this.chkDisponibles);
        this.Controls.Add(this.btnBuscar);
        this.Controls.Add(this.dgvLibros);
        this.Controls.Add(this.btnAgregar);
        this.Controls.Add(this.btnModificar);
        this.Controls.Add(this.btnEliminar);
        this.Controls.Add(this.btnAutores);
        this.Controls.Add(this.btnCategorias);
        this.Controls.Add(this.btnPrestamos);
        this.AcceptButton = this.btnBuscar;
        this.Load += new System.EventHandler(this.FrmPrincipal_Load);
        ((System.ComponentModel.ISupportInitialize)this.dgvLibros).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Label lblBienvenida;
    private System.Windows.Forms.Label lblBuscar;
    private System.Windows.Forms.ComboBox cboCampo;
    private System.Windows.Forms.TextBox txtBuscar;
    private System.Windows.Forms.CheckBox chkDisponibles;
    private System.Windows.Forms.Button btnBuscar;
    private System.Windows.Forms.DataGridView dgvLibros;
    private System.Windows.Forms.Button btnAgregar;
    private System.Windows.Forms.Button btnModificar;
    private System.Windows.Forms.Button btnEliminar;
    private System.Windows.Forms.Button btnAutores;
    private System.Windows.Forms.Button btnCategorias;
    private System.Windows.Forms.Button btnPrestamos;
}
