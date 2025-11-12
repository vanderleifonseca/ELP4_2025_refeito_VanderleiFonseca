using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoELP4_Paises_2025_Vanderlei_Fonseca
{
    internal class Banco
    {
        public static SqlConnection Abrir()
        { 
            string strcnn = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\projeto\ProjetoELP4_Paises_2025_Vanderlei_Fonseca\ProjetoELP4_Paises_2025_Vanderlei_Fonseca\ELP42025.mdf;Integrated Security=True";
            SqlConnection cnn = new SqlConnection(strcnn);
            cnn.Open();
            return cnn;
        }
    }
}
