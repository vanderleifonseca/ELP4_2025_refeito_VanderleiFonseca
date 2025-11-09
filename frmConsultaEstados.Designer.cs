namespace ProjetoELP4_Paises_2025_Vanderlei_Fonseca
{
    partial class frmConsultaEstados
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.colEstado = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colUf = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colCodigoPais = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colPais = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SuspendLayout();
            // 
            // ListV
            // 
            this.ListV.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colEstado,
            this.colUf,
            this.colCodigoPais,
            this.colPais});
            this.ListV.SelectedIndexChanged += new System.EventHandler(this.ListV_SelectedIndexChanged);
            // 
            // colEstado
            // 
            this.colEstado.Text = "Estado";
            this.colEstado.Width = 200;
            // 
            // colUf
            // 
            this.colUf.Text = "Uf";
            this.colUf.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // colCodigoPais
            // 
            this.colCodigoPais.Text = "Código Pais";
            this.colCodigoPais.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colCodigoPais.Width = 100;
            // 
            // colPais
            // 
            this.colPais.Text = "Pais";
            this.colPais.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colPais.Width = 200;
            // 
            // frmConsultaEstados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Name = "frmConsultaEstados";
            this.Text = "Consulta Estados";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ColumnHeader colEstado;
        private System.Windows.Forms.ColumnHeader colUf;
        private System.Windows.Forms.ColumnHeader colCodigoPais;
        private System.Windows.Forms.ColumnHeader colPais;
    }
}
