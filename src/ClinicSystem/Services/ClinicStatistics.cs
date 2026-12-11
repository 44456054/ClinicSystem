using ClinicSystem.Models;

namespace ClinicSystem.Services
{
    // كلاس العمليات الحسابية والإحصائية
    public class ClinicStatistics
    {
        private List<Appointment> _appointments;
        private List<Patient> _patients;

        // كونستركتور
        public ClinicStatistics(List<Appointment> appointments, List<Patient> patients)
        {
            _appointments = appointments;
            _patients = patients;
        }

        // عدد المرضى
        public int TotalPatients()
        {
            return _patients.Count;
        }

        // عدد المواعيد
        public int TotalAppointments()
        {
            return _appointments.Count;
        }

        // عدد المواعيد حسب الحالة
        public int CountByStatus(string status)
        {
            int count = 0;
            foreach (Appointment a in _appointments)
            {
                if (a.Status == status)
                    count++;
            }
            return count;
        }

        // إجمالي الإيرادات = مجموع رسوم المواعيد المكتملة
        public decimal TotalRevenue()
        {
            decimal sum = 0;
            foreach (Appointment a in _appointments)
            {
                if (a.Status == "مكتمل")
                    sum += a.Fee;
            }
            return sum;
        }

        // متوسط رسوم الكشف = الإجمالي ÷ عدد المكتملة
        public decimal AverageFee()
        {
            int completed = CountByStatus("مكتمل");
            if (completed == 0)
                return 0;
            return Math.Round(TotalRevenue() / completed, 2);
        }

        // أعلى رسوم كشف
        public decimal MaxFee()
        {
            decimal max = 0;
            foreach (Appointment a in _appointments)
            {
                if (a.Fee > max)
                    max = a.Fee;
            }
            return max;
        }

        // نسبة الإلغاء %
        public double CancellationRate()
        {
            if (TotalAppointments() == 0)
                return 0;
            double rate = CountByStatus("ملغي") * 100.0 / TotalAppointments();
            return Math.Round(rate, 1);
        }

        // القسم الأكثر زيارة (نعد زيارات كل قسم ونختار الأكبر)
        public string MostVisitedDepartment()
        {
            string best = "لا يوجد";
            int bestCount = 0;

            foreach (string dept in Appointment.Departments)
            {
                int count = 0;
                foreach (Appointment a in _appointments)
                {
                    if (a.Department == dept && a.Status != "ملغي")
                        count++;
                }

                if (count > bestCount)
                {
                    bestCount = count;
                    best = dept;
                }
            }
            return best;
        }

        // متوسط أعمار المرضى
        public double AveragePatientAge()
        {
            if (TotalPatients() == 0)
                return 0;
            int sum = 0;
            foreach (Patient p in _patients)
            {
                sum += p.Age;
            }
            return Math.Round((double)sum / TotalPatients(), 1);
        }

        // عدد المواعيد القادمة
        public int UpcomingAppointments()
        {
            int count = 0;
            foreach (Appointment a in _appointments)
            {
                if (a.Status == "محجوز" && a.AppointmentDate >= DateTime.Now)
                    count++;
            }
            return count;
        }
    }
}
