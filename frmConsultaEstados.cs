using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjetoELP4_Paises_2025_Vanderlei_Fonseca
{
    public partial class frmConsultaEstados : ProjetoELP4_Paises_2025_Vanderlei_Fonseca.frmConsultas
    {
        frmCadEstados ofrmCadEstados;
        Estados oEstado;
        CtrlEstados aCtrlEstados;

        public frmConsultaEstados()
        {
            InitializeComponent();
        }
        protected override void Pesquisar()
        {
        }
        protected override void Incluir()
        {
            //ofrmCadEstados.LimpaTxt();
            ofrmCadEstados.ConhecaObj(oEstado, aCtrlEstados);
            ofrmCadEstados.ShowDialog();
            this.CarregaLV();
        }
        protected override void Excluir()
        {
            ofrmCadEstados.ConhecaObj(oEstado, aCtrlEstados);
            ofrmCadEstados.ShowDialog();
        }
        protected override void Alterar()
        {
            ofrmCadEstados.ConhecaObj(oEstado, aCtrlEstados);
            //oFrmCadPaises.LimpaTxt();
            //oFrmCadPaises.CarregaTxt();
            ofrmCadEstados.ShowDialog();
        }
        public override void CarregaLV()
        {
            ListViewItem item = new ListViewItem(Convert.ToString(oEstado.Codigo));
            item.SubItems.Add(oEstado.Estado);
            item.SubItems.Add(oEstado.Uf);
            ListV.Items.Add(item);
        }
        public override void setFrmCadastro(object obj)
        {
            if (obj != null) ;
            {
                ofrmCadEstados = (frmCadEstados)obj;
            }
        }
        public override void ConhecaObj(object obj, object ctrl)
        {
            if (obj != null)
                oEstado = (Estados)obj;
            if (ctrl != null)
                aCtrlEstados = (CtrlEstados)ctrl;
        }

        private void ListV_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
