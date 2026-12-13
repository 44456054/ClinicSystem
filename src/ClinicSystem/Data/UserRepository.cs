using ClinicSystem.Models;
using Microsoft.Data.SqlClient;

namespace ClinicSystem.Data
{
    // عمليات جدول المستخدمين
    public class UserRepository
    {
        // التحقق من اسم المستخدم وكلمة المرور
        // يرجع المستخدم إذا كانت البيانات صحيحة، ويرجع null إذا كانت خطأ
        public User Login(string username, string password)
        {
            string sql = "SELECT * FROM Users WHERE Username = @user AND Password = @pass";

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@user", username);
                cmd.Parameters.AddWithValue("@pass", password);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    User user = new User(
                        Convert.ToInt32(reader["UserID"]),
                        reader["Username"].ToString(),
                        reader["FullName"].ToString(),
                        reader["Role"].ToString());
                    reader.Close();
                    return user;
                }
                reader.Close();
            }
            return null;
        }
    }
}
