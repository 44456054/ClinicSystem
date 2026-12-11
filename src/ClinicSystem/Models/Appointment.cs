namespace ClinicSystem.Models
{
    // كلاس الموعد (مرتبط بالمريض عن طريق PatientId)
    public class Appointment
    {
        // الحقول الخاصة (Encapsulation)
        private int _appointmentId;
        private int _patientId;
        private string _patientName;
        private DateTime _appointmentDate;
        private string _department;
        private decimal _fee;
        private string _status;

        // الأقسام والحالات المتاحة
        public static string[] Departments = { "الباطنية", "الأطفال", "الأسنان", "العظام", "الجلدية", "العيون" };
        public static string[] Statuses = { "محجوز", "مكتمل", "ملغي" };

        // كونستركتور افتراضي
        public Appointment()
        {
            _appointmentId = 0;
            _patientId = 0;
            _patientName = "";
            _appointmentDate = DateTime.Now;
            _department = "الباطنية";
            _fee = 0;
            _status = "محجوز";
        }

        // كونستركتور بمعاملات
        public Appointment(int appointmentId, int patientId, DateTime appointmentDate,
                           string department, decimal fee, string status)
        {
            AppointmentId = appointmentId;
            PatientId = patientId;
            AppointmentDate = appointmentDate;
            Department = department;
            Fee = fee;
            Status = status;
            _patientName = "";
        }

        // الخصائص (Properties)
        public int AppointmentId
        {
            get { return _appointmentId; }
            set { _appointmentId = value; }
        }

        public int PatientId
        {
            get { return _patientId; }
            set
            {
                if (value <= 0)
                    throw new Exception("يجب اختيار المريض.");
                _patientId = value;
            }
        }

        // اسم المريض (للعرض فقط - يأتي من JOIN)
        public string PatientName
        {
            get { return _patientName; }
            set { _patientName = value; }
        }

        public DateTime AppointmentDate
        {
            get { return _appointmentDate; }
            set { _appointmentDate = value; }
        }

        public string Department
        {
            get { return _department; }
            set
            {
                if (value == "")
                    throw new Exception("يجب اختيار القسم.");
                _department = value;
            }
        }

        public decimal Fee
        {
            get { return _fee; }
            set
            {
                if (value < 0)
                    throw new Exception("رسوم الكشف لا يمكن أن تكون بالسالب.");
                _fee = value;
            }
        }

        public string Status
        {
            get { return _status; }
            set
            {
                if (value == "")
                    throw new Exception("يجب اختيار حالة الموعد.");
                _status = value;
            }
        }
    }
}
