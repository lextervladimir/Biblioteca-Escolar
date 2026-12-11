namespace Biblioteca.WinForms;

partial class FrmLibro
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.lblTitulo = new System.Windows.Forms.Label();
        this.txtTitulo = new System.Windows.Forms.TextBox();
        this.lblAutor = new System.Windows.Forms.Label();
        this.cboAutor = new System.Windows.Forms.ComboBox();
        this.lblCategoria = new System.Windows.Forms.Label();
        this.cboCategoria = new System.Windows.Forms.ComboBox();
        this.btnGuardar = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // lblTitulo
        this.lblTitulo.Name = "lblTitulo";
        this.lblTitulo.Location = new System.Drawing.Point(15, 18);
        this.lblTitulo.Size = new System.Drawing.Size(90, 23);
        this.lblTitulo.TabIndex = 0;
        this.lblTitulo.Text = "Titulo:";
        // txtTitulo
        this.txtTitulo.Name = "txtTitulo";
        this.txtTitulo.Location = new System.Drawing.Point(110, 15);
        this.txtTitulo.Size = new System.Drawing.Size(290, 23);
        this.txtTitulo.TabIndex = 1;
        this.txtTitulo.MaxLength = 200;
        // lblAutor
        this.lblAutor.Name = "lblAutor";
        this.lblAutor.Location = new System.Drawing.Point(15, 53);
        this.lblAutor.Size = new System.Drawing.Size(90, 23);
        this.lblAutor.TabIndex = 2;
        this.lblAutor.Text = "Autor:";
        // cboAutor
        this.cboAutor.Name = "cboAutor";
        this.cboAutor.Location = new System.Drawing.Point(110, 50);
        this.cboAutor.Size = new System.Drawing.Size(290, 23);
        this.cboAutor.TabIndex = 3;
        this.cboAutor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        // lblCategoria
        this.lblCategoria.Name = "lblCategoria";
        this.lblCategoria.Location = new System.Drawing.Point(15, 88);
        this.lblCategoria.Size = new System.Drawing.Size(90, 23);
        this.lblCategoria.TabIndex = 4;
        this.lblCategoria.Text = "Categoria:";
        // cboCategoria
        this.cboCategoria.Name = "cboCategoria";
        this.cboCategoria.Location = new System.Drawing.Point(110, 85);
        this.cboCategoria.Size = new System.Drawing.Size(290, 23);
        this.cboCategoria.TabIndex = 5;
        this.cboCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        // btnGuardar
        this.btnGuardar.Name = "btnGuardar";
        this.btnGuardar.Location = new System.Drawing.Point(290, 125);
        this.btnGuardar.Size = new System.Drawing.Size(110, 30);
        this.btnGuardar.TabIndex = 6;
        this.btnGuardar.Text = "Guardar";
        this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
        // FrmLibro
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(420, 170);
        this.MinimumSize = new System.Drawing.Size(436, 209);
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Name = "FrmLibro";
        this.Text = "Libro";
        this.Controls.Add(this.lblTitulo);
        this.Controls.Add(this.txtTitulo);
        this.Controls.Add(this.lblAutor);
        this.Controls.Add(this.cboAutor);
        this.Controls.Add(this.lblCategoria);
        this.Controls.Add(this.cboCategoria);
        this.Controls.Add(this.btnGuardar);
        this.AcceptButton = this.btnGuardar;
        this.Load += new System.EventHandler(this.FrmLibro_Load);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Label lblTitulo;
    private System.Windows.Forms.TextBox txtTitulo;
    private System.Windows.Forms.Label lblAutor;
    private System.Windows.Forms.ComboBox cboAutor;
    private System.Windows.Forms.Label lblCategoria;
    private System.Windows.Forms.ComboBox cboCategoria;
    private System.Windows.Forms.Button btnGuardar;
}
