using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace randevuSistemi
{
    class Musteriler
    {
        public void musteriEkle(string query)
        {
            ConnectionString Myconnection = new ConnectionString();
            SqlConnection baglanti = Myconnection.GetCon();
            SqlCommand komut = new SqlCommand();
            komut.Connection = baglanti;
            baglanti.Open();
            komut.CommandText = query;
            komut.ExecuteNonQuery();
            baglanti.Close();
        }
        public void MusteriSil(string query)
        {
            ConnectionString Myconnection = new ConnectionString();
            SqlConnection baglanti = Myconnection.GetCon();
            SqlCommand komut = new SqlCommand();
            komut.Connection = baglanti;
            baglanti.Open();
            komut.CommandText = query;
            komut.ExecuteNonQuery();
            baglanti.Close();
        }
        public void MusteriGuncelle(string query)
        {
            ConnectionString Myconnection = new ConnectionString();
            SqlConnection baglanti = Myconnection.GetCon();
            SqlCommand komut = new SqlCommand();
            komut.Connection = baglanti;
            baglanti.Open();
            komut.CommandText = query;
            komut.ExecuteNonQuery();
            baglanti.Close();
        }
        public DataSet showMusteri(string query)
        {
            ConnectionString Myconnection = new ConnectionString();
            SqlConnection baglanti = Myconnection.GetCon();
            SqlCommand komut = new SqlCommand();
            komut.Connection = baglanti;
            komut.CommandText = query;
            SqlDataAdapter sda = new SqlDataAdapter(komut);
            DataSet ds=new DataSet();
            sda.Fill(ds);
            return ds;
        }

    }
}
