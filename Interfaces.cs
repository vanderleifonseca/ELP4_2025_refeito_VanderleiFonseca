using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoELP4_Paises_2025_Vanderlei_Fonseca
{
    internal class Interfaces
    {
        FrmConsultaPaises oFrmConsultaPaises;
        frmConsultaEstados oFrmConsultaEstados;
        frmConsultaCidades oFrmConsultaCidades;

        frmCadPaises oFrmCadPaises;
        frmCadEstados oFrmCadEstados;
        frmCadCidades oFrmCadCidades;

        public Interfaces()
        {
            oFrmConsultaPaises  = new FrmConsultaPaises();
            oFrmConsultaEstados = new frmConsultaEstados();
            oFrmConsultaCidades = new frmConsultaCidades();

            oFrmCadPaises  = new frmCadPaises();
            oFrmCadEstados = new frmCadEstados();
            oFrmCadCidades = new frmCadCidades();

            oFrmConsultaPaises.setFrmCadastro(oFrmCadPaises);
            oFrmConsultaEstados.setFrmCadastro(oFrmCadEstados);
            oFrmConsultaCidades.setFrmCadastro(oFrmCadCidades);

            //VER DEPOIS ESSAS DUAS LINHAS ABAIXO

            oFrmCadEstados.setFrmConsultaPaises(oFrmConsultaPaises);
            //oFrmCadCidades.setFrmConsultaEstados(oFrmConsultaEstados);

        }
        public void PecaPaises(object obj, object ctrl)
        {
            oFrmConsultaPaises.ConhecaObj(obj, ctrl);
            oFrmConsultaPaises.ShowDialog();
        }
        public void PecaEstados(object obj, object ctrl)
        {
            oFrmConsultaEstados.ConhecaObj(obj, ctrl);
            oFrmConsultaEstados.ShowDialog();
        }
        public void PecaCidades(object obj, object ctrl)
        {

            oFrmConsultaCidades.ShowDialog();
        }
    }
}
