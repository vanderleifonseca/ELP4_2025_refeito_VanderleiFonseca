using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ProjetoELP4_Paises_2025_Vanderlei_Fonseca
{
    internal class DaoPaises:DAO<Paises>
    {
        
        public override string Excluir(object obj)
        {
            return null;
        }
        public override string Salvar(object obj)
        {
            Paises oPais = (Paises)obj;
            string mSql = "", mOk = "";
            if (oPais.Codigo == 0)
            {
                mSql = "insert into paises (Pais, Sigla, DDI, Moeda, datcad, ultalt) values(@pais, @sigla, @ddi, @moeda, @datcad, @ultalt)";
            }
            else
                mSql = "update paises set pais=@pais, sigla=@sigla, ddi=@ddi, moeda=@moeda, datcad=@datcad, ultalt=@ultalt where id=@codigo";
            using (SqlCommand cmd = new SqlCommand(mSql, cnn))
            {
                cmd.Parameters.AddWithValue("@Pais", oPais.Pais);
                cmd.Parameters.AddWithValue("@Sigla", oPais.Sigla);
                cmd.Parameters.AddWithValue("@DDI", oPais.Ddi);
                cmd.Parameters.AddWithValue("@Moeda", oPais.Moeda);
                cmd.Parameters.AddWithValue("datcad", oPais.Datcad);
                cmd.Parameters.AddWithValue("@ultalt", oPais.Ultalt);
                cmd.ExecuteNonQuery();

                cmd.CommandText = "Select @@IDENTITY";
            }
                return mOk;
        }
        public override List<Paises> Listar()
        {
            return null;
        }
        public override Object CarregaObj(int chave)
        {
            return null;
        }
        public override List<Paises> Pesquisar(string chave)
        {
            return null;
        }
    }
}
