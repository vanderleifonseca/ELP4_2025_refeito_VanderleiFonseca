using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjetoELP4_Paises_2025_Vanderlei_Fonseca
{
    public partial class frmConsultaCidades : ProjetoELP4_Paises_2025_Vanderlei_Fonseca.frmConsultas
    {
        frmCadCidades oFrmCadCidades;
        Cidades aCidade;
        CtrlCidades aCtrlCidades;
        public frmConsultaCidades()
        {
            InitializeComponent();
        }
        protected override void Pesquisar()
        {
        }
        protected override void Incluir()
        {
            oFrmCadCidades.ConhecaObj(aCidade, aCtrlCidades);
            oFrmCadCidades.ShowDialog();
            this.CarregaLV();
        }
        protected override void Excluir()
        {
            oFrmCadCidades.ConhecaObj(aCidade, aCtrlCidades);
            oFrmCadCidades.ShowDialog();
        }
        protected override void Alterar()
        {
            oFrmCadCidades.ConhecaObj(aCidade, aCtrlCidades);
            oFrmCadCidades.ShowDialog();
        }
        public override void CarregaLV()
        {
            ListViewItem item = new ListViewItem(Convert.ToString(aCidade.Codigo));    
            item.SubItems.Add(aCidade.Cidade);
            item.SubItems.Add(aCidade.Ddd);
            ListV.Items.Add(item);
        }
        public override void setFrmCadastro(object obj)
        {
            if (obj != null)
            {
                oFrmCadCidades = (frmCadCidades)obj;
            }
        }
        public override void ConhecaObj(object obj, object ctrl)
        {
            if (obj != null)
                aCidade = (Cidades)obj;
            if (ctrl != null)
                aCtrlCidades = (CtrlCidades)ctrl;
        }
    }
}
