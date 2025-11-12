using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoELP4_Paises_2025_Vanderlei_Fonseca
{
    internal class Controller
    {
        
        public Controller()
        { 
        }
        public virtual string Salvar(object obj)
        {
            return null;
        }
        public virtual string Excluir(object obj)
        {
            return null;
        }
        public virtual List<object> Listar()
        {
            return new List<object>();
        }
        public virtual Object CarregarObj(int chave)
        {
            return null;
        }
        public virtual List<object> Pesquisar(string chave)
        {
            return null;
        }

    }
}
