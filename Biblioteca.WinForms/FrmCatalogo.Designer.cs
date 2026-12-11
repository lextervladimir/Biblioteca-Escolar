namespace Biblioteca.WinForms;

partial class FrmCatalogo
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.lstElementos = new System.Windows.Forms.ListBox();
        this.txtNombre = new System.Windows.Forms.TextBox();
        this.btnRegistrar = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // lstElementos
        this.lstElementos.Name = "lstElementos";
        this.lstElementos.Location = new System.Drawing.Point(12, 12);
        this.lstElementos.Size = new System.Drawing.Size(336, 260);
        this.lstElementos.TabIndex = 0;
        this.lstElementos.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        // txtNombre
        this.txtNombre.Name = "txtNombre";
        this.txtNombre.Location = new System.Drawing.Point(12, 291);
        this.txtNombre.Size = new System.Drawing.Size(215, 23);
        this.txtNombre.TabIndex = 1;
        this.txtNombre.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtNombre.MaxLength = 100;
        // btnRegistrar
        this.btnRegistrar.Name = "btnRegistrar";
        this.btnRegistrar.Location = new System.Drawing.Point(238, 287);
        this.btnRegistrar.Size = new System.Drawing.Size(110, 30);
        this.btnRegistrar.TabIndex = 2;
        this.btnRegistrar.Text = "Registrar";
        this.btnRegistrar.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
        // FrmCatalogo
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(360, 330);
        this.MinimumSize = new System.Drawing.Size(376, 369);
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Name = "FrmCatalogo";
        this.Text = "Catalogo";
        this.Controls.Add(this.lstElementos);
        this.Controls.Add(this.txtNombre);
        this.Controls.Add(this.btnRegistrar);
        this.AcceptButton = this.btnRegistrar;
        this.Load += new System.EventHandler(this.FrmCatalogo_Load);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.ListBox lstElementos;
    private System.Windows.Forms.TextBox txtNombre;
    private System.Windows.Forms.Button btnRegistrar;
}
