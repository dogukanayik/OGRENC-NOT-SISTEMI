using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Öğrenci_Not_Sistemi
{
    internal class sqlbaglantisi
    {
        public SqlConnection baglan()
        {
            SqlConnection baglan = new SqlConnection("Data Source=DO¦UKAN\\MSSQLSERVERR;Initial Catalog=Db_OgrenciNotSistemi;Integrated Security=True");
            baglan.Open();
            return baglan;  
        }


            
    }
}
