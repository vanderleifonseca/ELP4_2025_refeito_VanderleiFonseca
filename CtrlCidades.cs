using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoELP4_Paises_2025_Vanderlei_Fonseca
{
    internal class CtrlCidades:Controller
    {
        ColCidades aColCidades;
        DaoCidades aDaoCidades;

        public CtrlCidades()
        {
            aColCidades = new ColCidades();
        }
        public override string Salvar(object obj)
        {
            return aDaoCidades.Salvar(obj);
        }
    }
}
