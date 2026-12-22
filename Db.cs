using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QLSach
{
    static class Db
    {
        static string ConnStr => ConfigurationManager.ConnectionStrings["QLSach"].ConnectionString;

        public static DataTable Query(string sql, params SqlParameter[] p)
        {
            using (var da = new SqlDataAdapter(sql, ConnStr))
            {
                da.SelectCommand.Parameters.AddRange(p);
                var table = new DataTable();
                da.Fill(table);
                return table;
            }
        }

        public static int Execute(string sql, params SqlParameter[] p)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(p);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
