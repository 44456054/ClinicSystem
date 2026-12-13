namespace ClinicSystem.Models
{
    // كلاس المستخدم (للدخول إلى النظام)
    public class User
    {
        // الحقول الخاصة (Encapsulation)
        private int _userId;
        private string _username;
        private string _fullName;
        private string _role;

        // كونستركتور افتراضي
        public User()
        {
            _userId = 0;
            _username = "";
            _fullName = "";
            _role = "موظف";
        }

        // كونستركتور بمعاملات
        public User(int userId, string username, string fullName, string role)
        {
            _userId = userId;
            _username = username;
            _fullName = fullName;
            _role = role;
        }

        // الخصائص (Properties)
        public int UserId
        {
            get { return _userId; }
        }

        public string Username
        {
            get { return _username; }
        }

        public string FullName
        {
            get { return _fullName; }
        }

        public string Role
        {
            get { return _role; }
        }

        // هل المستخدم مدير؟
        public bool IsAdmin()
        {
            return _role == "مدير";
        }
    }
}
