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
            foreach (var ocidade in aLista)
            {
                if (ocidade.Cidade.Equals(nome, StringComparison.OrdinalIgnoreCase))
                    return ocidade;
            }
            return null;
        }
    }
}
