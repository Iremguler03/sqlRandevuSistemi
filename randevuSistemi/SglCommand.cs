using System.Data.SqlClient;

namespace randevuSistemi
{
    internal class SglCommand
    {
        public SqlConnection Connection { get; internal set; }

        internal void ExecuteNonQuery()
        {
            throw new NotImplementedException();
        }
    }
}