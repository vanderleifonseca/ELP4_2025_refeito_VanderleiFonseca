using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjetoELP4_Paises_2025_Vanderlei_Fonseca
{
    public partial class frmCadastros : ProjetoELP4_Paises_2025_Vanderlei_Fonseca.Frm
    {

        public frmCadastros()
        {
            InitializeComponent();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            Salvar();
            Sair();
        }
        public virtual void Salvar()
        {
        }
        public virtual void CarregaTxt()
        {
        }
        public virtual void LimpaTxt()
        {
        }
        public virtual void BloquearTxt()
        {
        }
        public virtual void DesbloquearTxt()
        {
        }
    }
}
