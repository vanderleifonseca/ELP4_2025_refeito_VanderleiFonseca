using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoELP4_Paises_2025_Vanderlei_Fonseca
{
    internal class ColCidades : Colecoes<Cidades>
    {
        public Cidades BuscarPorCidade(string nome)
        {
            foreach (var acidade in aLista)
            {
                if (acidade.Cidade.Equals(nome, StringComparison.OrdinalIgnoreCase))
                    return acidade;
            }
            return null;
        }
        public override void Imprimir()
        {
              foreach (var aCidade in aLista)
              {
                Console.WriteLine($"Cidade : {aCidade.Cidade}");
                Console.WriteLine($"DDD : {aCidade.Ddd}");
                Console.WriteLine($"Estado : {aCidade.OEstado.Estado}");
            }
        }
    }
}
