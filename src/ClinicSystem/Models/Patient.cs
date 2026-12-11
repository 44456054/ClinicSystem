namespace ClinicSystem.Models
{
    // كلاس المريض
    public class Patient
    {
        // الحقول الخاصة (Encapsulation)
        private int _patientId;
        private string _fullName;
        private string _phone;
        private string _gender;
        private DateTime _birthDate;

        // كونستركتور افتراضي
        public Patient()
        {
            _patientId = 0;
            _fullName = "";
            _phone = "";
            _gender = "ذكر";
            _birthDate = DateTime.Today;
        }

        // كونستركتور بمعاملات
        public Patient(int patientId, string fullName, string phone, string gender, DateTime birthDate)
        {
            PatientId = patientId;
            FullName = fullName;
            Phone = phone;
            Gender = gender;
            BirthDate = birthDate;
        }

        // الخصائص (Properties)
        public int PatientId
        {
            get { return _patientId; }
            set { _patientId = value; }
        }

        public string FullName
        {
            get { return _fullName; }
            set
            {
                if (value.Trim().Length < 3)
                    throw new Exception("اسم المريض يجب أن يكون 3 أحرف على الأقل.");
                _fullName = value.Trim();
            }
        }

        public string Phone
        {
            get { return _phone; }
            set
            {
                string phone = value.Trim();

                // تحويل الأرقام العربية إلى أرقام إنجليزية
                string arabicDigits = "٠١٢٣٤٥٦٧٨٩";
                for (int i = 0; i < 10; i++)
                {
                    phone = phone.Replace(arabicDigits[i].ToString(), i.ToString());
                }

                if (phone.Length != 10 || !phone.StartsWith("05"))
                    throw new Exception("رقم الجوال يجب أن يتكون من 10 أرقام ويبدأ بـ 05.");

                foreach (char c in phone)
                {
                    if (c < '0' || c > '9')
                        throw new Exception("رقم الجوال يجب أن يحتوي على أرقام فقط.");
                }

                _phone = phone;
            }
        }

        public string Gender
        {
            get { return _gender; }
            set
            {
                if (value != "ذكر" && value != "أنثى")
                    throw new Exception("يجب اختيار الجنس.");
                _gender = value;
            }
        }

        public DateTime BirthDate
        {
            get { return _birthDate; }
            set
            {
                if (value.Date > DateTime.Today)
                    throw new Exception("تاريخ الميلاد لا يمكن أن يكون في المستقبل.");
                _birthDate = value.Date;
            }
        }

        // خاصية للقراءة فقط: تحسب العمر من تاريخ الميلاد
        public int Age
        {
            get
            {
                int age = DateTime.Today.Year - _birthDate.Year;
                if (_birthDate > DateTime.Today.AddYears(-age))
                    age--;
                return age;
            }
        }
    }
}
