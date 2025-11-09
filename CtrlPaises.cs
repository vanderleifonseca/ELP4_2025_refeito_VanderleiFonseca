using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoELP4_Paises_2025_Vanderlei_Fonseca
{
    internal class CtrlPaises:Controller
    {
        ColPaises aColPaises;
        public CtrlPaises()
        {
            aColPaises = new ColPaises();
        }
        public override void Salvar(object obj)
        {
            Paises oPais = (Paises)obj;
            if (oPais.Codigo == 0)
            {
                aColPaises.Inserir((Paises)obj);
            }
            else
            {
                
            }
        }
    }
}
