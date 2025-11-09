using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoELP4_Paises_2025_Vanderlei_Fonseca
{
    internal class ColPaises : Colecoes<Paises>
    {
        public Paises BuscarPorSigla(string sigla)
        {
            foreach (var opais in aLista)
            {
                if (opais.Sigla.Equals(sigla, StringComparison.OrdinalIgnoreCase))
                    return opais;
            }
            return null;
        }

        public override void Imprimir()
        {
            foreach (var oPais in aLista)
            {
                Console.WriteLine($"País: {oPais.Pais}");
                Console.WriteLine($"Sigla: {oPais.Sigla}");
                Console.WriteLine($"DDI: {oPais.Ddi}");
                Console.WriteLine($"Moeda: {oPais.Moeda}");
            }
        }
    }
}
