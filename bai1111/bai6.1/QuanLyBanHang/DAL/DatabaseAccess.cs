using MySql.Data.MySqlClient;

namespace QuanLyBanHang.DAL
{
    public class DatabaseAccess
    {
        protected static string connectionString = "Server=localhost;Database=SalesDB;Uid=root;Pwd=123456;Port=3307;Charset=utf8;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
