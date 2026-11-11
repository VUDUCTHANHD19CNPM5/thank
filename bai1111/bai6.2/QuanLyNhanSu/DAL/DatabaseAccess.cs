using MySql.Data.MySqlClient;

namespace QuanLyNhanSu.DAL
{
    public class DatabaseAccess
    {
        protected static string connectionString = "Server=localhost;Database=HRMDB;Uid=root;Pwd=123456;Port=3307;Charset=utf8;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
