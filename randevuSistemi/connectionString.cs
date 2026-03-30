using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace randevuSistemi
{
    class ConnectionString
    {

        public SqlConnection GetCon()
        {
            SqlConnection baglanti = new SqlConnection();
            baglanti.ConnectionString = @"Data Source=LAPTOP-OK1REPRB\SQLEXPRESS;Initial Catalog=GuzellikSalonuDb;Integrated Security=True";
            return baglanti;

        }
    }
}