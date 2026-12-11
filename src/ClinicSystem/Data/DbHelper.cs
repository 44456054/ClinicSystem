using Microsoft.Data.SqlClient;

namespace ClinicSystem.Data
{
    // كلاس الاتصال بقاعدة البيانات
    public class DbHelper
    {
        // جملة الاتصال (عدّل اسم السيرفر إذا كان مختلف عندك)
        public static string ConnectionString =
            @"Server=.\SQLEXPRESS;Database=ClinicDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
