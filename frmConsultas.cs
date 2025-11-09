using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjetoELP4_Paises_2025_Vanderlei_Fonseca
{
    public partial class frmConsultas : ProjetoELP4_Paises_2025_Vanderlei_Fonseca.Frm
    {
        public frmConsultas()
        {
            InitializeComponent();
        }
        protected virtual void Pesquisar()
        {
            
        }
        protected virtual void Incluir()
        {
        }
        protected virtual void Excluir()
        {
        }
        protected virtual void Alterar()
        {
        }
        public virtual void CarregaLV()
        {

        }
        public virtual void setFrmCadastro(object obj)
        { 
        }
        private void btnIncluir_Click(object sender, EventArgs e)
        {
            Incluir();
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            Alterar();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            Excluir();
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            Pesquisar();
        }
    }
}
