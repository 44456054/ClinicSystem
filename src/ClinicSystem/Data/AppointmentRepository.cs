using ClinicSystem.Models;
using Microsoft.Data.SqlClient;

namespace ClinicSystem.Data
{
    // عمليات جدول المواعيد
    public class AppointmentRepository
    {
        // SELECT: جلب المواعيد مع اسم المريض (JOIN بين الجدولين)
        public List<Appointment> GetAll(string status)
        {
            List<Appointment> list = new List<Appointment>();

            string sql = "SELECT a.*, p.FullName FROM Appointments a " +
                         "INNER JOIN Patients p ON a.PatientID = p.PatientID";

            // الفلترة حسب الحالة
            if (status != "الكل")
                sql += " WHERE a.Status = @status";

            sql += " ORDER BY a.AppointmentDate DESC";

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                if (status != "الكل")
                    cmd.Parameters.AddWithValue("@status", status);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Appointment a = new Appointment(
                        Convert.ToInt32(reader["AppointmentID"]),
                        Convert.ToInt32(reader["PatientID"]),
                        Convert.ToDateTime(reader["AppointmentDate"]),
                        reader["Department"].ToString(),
                        Convert.ToDecimal(reader["Fee"]),
                        reader["Status"].ToString());
                    a.PatientName = reader["FullName"].ToString();
                    list.Add(a);
                }
                reader.Close();
            }
            return list;
        }

        // التحقق من تعارض المواعيد:
        // هل يوجد موعد آخر (غير ملغي) في نفس القسم خلال نصف ساعة من نفس الوقت؟
        public bool HasConflict(string department, DateTime date, int excludeId)
        {
            string sql = "SELECT COUNT(*) FROM Appointments " +
                         "WHERE Department = @dept AND Status <> N'ملغي' AND AppointmentID <> @id " +
                         "AND ABS(DATEDIFF(MINUTE, AppointmentDate, @date)) < 30";

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@dept", department);
                cmd.Parameters.AddWithValue("@id", excludeId);
                cmd.Parameters.AddWithValue("@date", date);
                conn.Open();

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        // INSERT: حجز موعد
        public void Add(Appointment a)
        {
            string sql = "INSERT INTO Appointments (PatientID, AppointmentDate, Department, Fee, Status) " +
                         "VALUES (@pid, @date, @dept, @fee, @status)";

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@pid", a.PatientId);
                cmd.Parameters.AddWithValue("@date", a.AppointmentDate);
                cmd.Parameters.AddWithValue("@dept", a.Department);
                cmd.Parameters.AddWithValue("@fee", a.Fee);
                cmd.Parameters.AddWithValue("@status", a.Status);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // UPDATE: تعديل موعد
        public void Update(Appointment a)
        {
            string sql = "UPDATE Appointments SET PatientID = @pid, AppointmentDate = @date, " +
                         "Department = @dept, Fee = @fee, Status = @status WHERE AppointmentID = @id";

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", a.AppointmentId);
                cmd.Parameters.AddWithValue("@pid", a.PatientId);
                cmd.Parameters.AddWithValue("@date", a.AppointmentDate);
                cmd.Parameters.AddWithValue("@dept", a.Department);
                cmd.Parameters.AddWithValue("@fee", a.Fee);
                cmd.Parameters.AddWithValue("@status", a.Status);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // DELETE: حذف موعد
        public void Delete(int appointmentId)
        {
            string sql = "DELETE FROM Appointments WHERE AppointmentID = @id";

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", appointmentId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
