using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjetoELP4_Paises_2025_Vanderlei_Fonseca
{
    public partial class frmCadEstados : ProjetoELP4_Paises_2025_Vanderlei_Fonseca.frmCadastros
    {
        FrmConsultaPaises oFrmConsultaPaises;
        Estados oEstados;
        CtrlEstados aCtrlEstados;
        public frmCadEstados()
        {
            InitializeComponent();
        }
        public void setFrmConsultaPaises(object obj)
        {
            if (obj != null)
            {
                oFrmConsultaPaises = (FrmConsultaPaises)obj;
            }
        }
        public override void ConhecaObj(object obj, object ctrl)
        {
            oEstados = (Estados)obj;
            aCtrlEstados = (CtrlEstados)ctrl;
        }
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string btnSair = oFrmConsultaPaises.btnSair.Text;
            oFrmConsultaPaises.btnSair.Text = "Selecionar";
            oFrmConsultaPaises.ConhecaObj(oEstados.OPais, aCtrlEstados);
            oFrmConsultaPaises.ShowDialog();
            this.txtCodigoPais.Text = Convert.ToString(oEstados.OPais.Codigo);
            this.txtPais.Text = oEstados.OPais.Pais.ToString();
            oFrmConsultaPaises.btnSair.Text = btnSair;
        }

        public override void Salvar()
        {
            //if (MessageDlg("Confirma (S/N)") == "S")

            oEstados.Codigo = Convert.ToInt32(txtCodigo.Text);
            //oEstados.Estado   = txtEstado.Text;
            //oEstados.Uf    = txtUf.Text;
            aCtrlEstados.Salvar(oEstados);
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

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
