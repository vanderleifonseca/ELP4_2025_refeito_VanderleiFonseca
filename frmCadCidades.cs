using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjetoELP4_Paises_2025_Vanderlei_Fonseca
{
    public partial class frmCadCidades : ProjetoELP4_Paises_2025_Vanderlei_Fonseca.frmCadastros
    {
        frmConsultaEstados oFrmConsultaEstados;
        Cidades aCidades;
        CtrlCidades aCtrlCidades;
        public frmCadCidades()
        {
            InitializeComponent();
        }
        public void setFrmConsEstados(object obj)
        {
            if (obj != null);
            {
                oFrmConsultaEstados = (frmConsultaEstados)obj;
            }

        }
        public override void ConhecaObj(object obj, object ctrl)
        {
        }
        public override void Salvar()
        {
            //if (MessageDlg("Confirma (S/N)") == "S")

            aCidades.Codigo = Convert.ToInt32(txtCodigo.Text);
            //aCidades.Cidade   = txtCidades.Text;
            //aCidades.Ddd    = txtDdd.Text;
            aCtrlCidades.Salvar(aCidades);
        }
        public override void CarregaTxt()
        {
        }
        public override void LimpaTxt()
        {
        }
        public override void BloquearTxt()
        {
        }
        public override void DesbloquearTxt()
        {
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
