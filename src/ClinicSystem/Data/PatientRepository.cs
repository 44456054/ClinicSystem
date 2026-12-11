using ClinicSystem.Models;
using Microsoft.Data.SqlClient;

namespace ClinicSystem.Data
{
    // عمليات جدول المرضى
    public class PatientRepository
    {
        // SELECT: جلب المرضى (مع البحث)
        public List<Patient> GetAll(string search)
        {
            List<Patient> patients = new List<Patient>();

            string sql = "SELECT * FROM Patients WHERE FullName LIKE @search OR Phone LIKE @search ORDER BY PatientID";

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@search", "%" + search + "%");
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Patient p = new Patient(
                        Convert.ToInt32(reader["PatientID"]),
                        reader["FullName"].ToString(),
                        reader["Phone"].ToString(),
                        reader["Gender"].ToString(),
                        Convert.ToDateTime(reader["BirthDate"]));
                    patients.Add(p);
                }
                reader.Close();
            }
            return patients;
        }

        // INSERT: إضافة مريض
        public void Add(Patient p)
        {
            string sql = "INSERT INTO Patients (FullName, Phone, Gender, BirthDate) VALUES (@name, @phone, @gender, @birth)";

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@name", p.FullName);
                    cmd.Parameters.AddWithValue("@phone", p.Phone);
                    cmd.Parameters.AddWithValue("@gender", p.Gender);
                    cmd.Parameters.AddWithValue("@birth", p.BirthDate);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                // 2627 = قيمة مكررة (رقم الجوال UNIQUE)
                if (ex.Number == 2627)
                    throw new Exception("رقم الجوال مسجّل لمريض آخر.");
                throw;
            }
        }

        // UPDATE: تعديل مريض
        public void Update(Patient p)
        {
            string sql = "UPDATE Patients SET FullName = @name, Phone = @phone, Gender = @gender, BirthDate = @birth WHERE PatientID = @id";

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", p.PatientId);
                    cmd.Parameters.AddWithValue("@name", p.FullName);
                    cmd.Parameters.AddWithValue("@phone", p.Phone);
                    cmd.Parameters.AddWithValue("@gender", p.Gender);
                    cmd.Parameters.AddWithValue("@birth", p.BirthDate);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                    throw new Exception("رقم الجوال مسجّل لمريض آخر.");
                throw;
            }
        }

        // DELETE: حذف مريض
        public void Delete(int patientId)
        {
            string sql = "DELETE FROM Patients WHERE PatientID = @id";

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", patientId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                // 547 = المريض مرتبط بمواعيد (المفتاح الأجنبي FK)
                if (ex.Number == 547)
                    throw new Exception("لا يمكن حذف هذا المريض لأن لديه مواعيد. احذف مواعيده أولاً.");
                throw;
            }
        }
    }
}
