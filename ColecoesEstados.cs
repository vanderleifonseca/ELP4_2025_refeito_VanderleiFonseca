using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoELP4_Paises_2025_Vanderlei_Fonseca
{
    internal class ColEstados : Colecoes<Estados>
    {
        public Estados BuscarPorUf(string sigla)
        {
            foreach (var oestados in aLista)
            {
                if (oestados.Uf.Equals(sigla, StringComparison.OrdinalIgnoreCase))
                    return oestados;
            }
            return null;
        }
        public override void Imprimir()
        {
              foreach (var oEstado in aLista)
              {
                Console.WriteLine($"Estado : {oEstado.Estado}");
                Console.WriteLine($"UF : {oEstado.Uf}");
                Console.WriteLine($"País : {oEstado.OPais.Pais}");
            }
        }
    }
}
