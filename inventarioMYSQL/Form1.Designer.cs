using System.Windows.Forms;

namespace inventarioMYSQL
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblCodigo = new System.Windows.Forms.Label();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnDescontinuar = new System.Windows.Forms.Button();
            this.dgvProductos = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
            this.SuspendLayout();

            // Label Código
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Location = new System.Drawing.Point(20, 20);
            this.lblCodigo.Text = "Código de barras:";

            // TextBox Código
            this.txtCodigo.Location = new System.Drawing.Point(150, 17);
            this.txtCodigo.Size = new System.Drawing.Size(250, 27);
            this.txtCodigo.Name = "txtCodigo";

            // Botón Buscar
            this.btnBuscar.Location = new System.Drawing.Point(420, 17);
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);

            // Botón Descontinuar
            this.btnDescontinuar.Location = new System.Drawing.Point(540, 17);
            this.btnDescontinuar.Text = "Descontinuar";
            this.btnDescontinuar.Click += new System.EventHandler(this.btnDescontinuar_Click);

            // DataGridView
            this.dgvProductos.Location = new System.Drawing.Point(20, 60);
            this.dgvProductos.Size = new System.Drawing.Size(750, 300);
            this.dgvProductos.ReadOnly = true;
            this.dgvProductos.AllowUserToAddRows = false;
            this.dgvProductos.AllowUserToDeleteRows = false;
            this.dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvProductos.MultiSelect = false;

            // Form principal
            this.ClientSize = new System.Drawing.Size(800, 400);
            this.Controls.Add(this.lblCodigo);
            this.Controls.Add(this.txtCodigo);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.btnDescontinuar);
            this.Controls.Add(this.dgvProductos);
            this.Text = "Inventario - Productos";
            this.Load += new System.EventHandler(this.Form1_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnDescontinuar;
        private System.Windows.Forms.DataGridView dgvProductos;
    }
}