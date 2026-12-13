using ClinicSystem.Data;
using ClinicSystem.Models;
using ClinicSystem.Services;
using Microsoft.Data.SqlClient;

namespace ClinicSystem
{
    public partial class MainForm : Form
    {
        PatientRepository patientRepo = new PatientRepository();
        AppointmentRepository appointmentRepo = new AppointmentRepository();

        // رقم السجل المختار من الجدول (0 = ما فيه اختيار)
        int selectedPatientId = 0;
        int selectedAppointmentId = 0;

        // المستخدم اللي سجّل دخول
        User currentUser;

        public MainForm(User user)
        {
            InitializeComponent();
            currentUser = user;
        }

        // ===================== عند فتح البرنامج =====================
        private void MainForm_Load(object sender, EventArgs e)
        {
            // الترحيب بالمستخدم في عنوان النافذة
            this.Text = "نظام إدارة العيادة - مرحباً " + currentUser.FullName + " (" + currentUser.Role + ")";

            // الموظف لا يستطيع الحذف، فقط المدير
            if (!currentUser.IsAdmin())
            {
                btnDeletePatient.Enabled = false;
                btnDeleteApp.Enabled = false;
            }

            cmbGender.Items.Add("ذكر");
            cmbGender.Items.Add("أنثى");
            cmbGender.SelectedIndex = 0;

            cmbDepartment.Items.AddRange(Appointment.Departments);
            cmbDepartment.SelectedIndex = 0;

            cmbStatus.Items.AddRange(Appointment.Statuses);
            cmbStatus.SelectedIndex = 0;

            cmbFilterStatus.Items.Add("الكل");
            cmbFilterStatus.Items.AddRange(Appointment.Statuses);
            cmbFilterStatus.SelectedIndex = 0;

            LoadPatients();
            LoadPatientsCombo();
            LoadAppointments();
            LoadStatistics();
        }

        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabStats)
                LoadStatistics();
        }

        // =========================================================
        //                         المرضى
        // =========================================================
        private void LoadPatients()
        {
            try
            {
                List<Patient> patients = patientRepo.GetAll(txtSearchPatient.Text.Trim());
                dgvPatients.DataSource = null;
                dgvPatients.DataSource = patients;
                lblPatientCount.Text = "عدد المرضى: " + patients.Count;

                dgvPatients.Columns["PatientId"].HeaderText = "رقم المريض";
                dgvPatients.Columns["FullName"].HeaderText = "الاسم الكامل";
                dgvPatients.Columns["Phone"].HeaderText = "الجوال";
                dgvPatients.Columns["Gender"].HeaderText = "الجنس";
                dgvPatients.Columns["BirthDate"].HeaderText = "تاريخ الميلاد";
                dgvPatients.Columns["BirthDate"].DefaultCellStyle.Format = "yyyy/MM/dd";
                dgvPatients.Columns["Age"].HeaderText = "العمر";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("تعذّر الاتصال بقاعدة البيانات:\n" + ex.Message, "خطأ");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ");
            }
        }

        private void LoadPatientsCombo()
        {
            try
            {
                cmbPatient.DataSource = patientRepo.GetAll("");
                cmbPatient.DisplayMember = "FullName";
                cmbPatient.ValueMember = "PatientId";
                cmbPatient.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ");
            }
        }

        private void btnAddPatient_Click(object sender, EventArgs e)
        {
            try
            {
                // إنشاء كائن من الكلاس (التحقق من البيانات يتم داخل الـ Properties)
                Patient p = new Patient(0, txtName.Text, txtPhone.Text, cmbGender.Text, dtpBirth.Value);
                patientRepo.Add(p);

                MessageBox.Show("تمت إضافة المريض بنجاح.", "تم");
                ClearPatientFields();
                RefreshAll();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("خطأ في قاعدة البيانات:\n" + ex.Message, "خطأ");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "تنبيه");
            }
        }

        private void btnUpdatePatient_Click(object sender, EventArgs e)
        {
            if (selectedPatientId == 0)
            {
                MessageBox.Show("اختر مريضاً من الجدول أولاً.", "تنبيه");
                return;
            }

            try
            {
                Patient p = new Patient(selectedPatientId, txtName.Text, txtPhone.Text, cmbGender.Text, dtpBirth.Value);
                patientRepo.Update(p);

                MessageBox.Show("تم تعديل بيانات المريض بنجاح.", "تم");
                ClearPatientFields();
                RefreshAll();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("خطأ في قاعدة البيانات:\n" + ex.Message, "خطأ");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "تنبيه");
            }
        }

        private void btnDeletePatient_Click(object sender, EventArgs e)
        {
            if (selectedPatientId == 0)
            {
                MessageBox.Show("اختر مريضاً من الجدول أولاً.", "تنبيه");
                return;
            }

            DialogResult answer = MessageBox.Show("هل أنت متأكد من حذف المريض؟", "تأكيد", MessageBoxButtons.YesNo);
            if (answer != DialogResult.Yes)
                return;

            try
            {
                patientRepo.Delete(selectedPatientId);

                MessageBox.Show("تم حذف المريض بنجاح.", "تم");
                ClearPatientFields();
                RefreshAll();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("خطأ في قاعدة البيانات:\n" + ex.Message, "خطأ");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "تنبيه");
            }
        }

        private void btnClearPatient_Click(object sender, EventArgs e)
        {
            ClearPatientFields();
        }

        // سجل المريض: كل مواعيده + إجمالي المدفوع
        private void btnPatientHistory_Click(object sender, EventArgs e)
        {
            if (selectedPatientId == 0)
            {
                MessageBox.Show("اختر مريضاً من الجدول أولاً.", "تنبيه");
                return;
            }

            try
            {
                List<Appointment> all = appointmentRepo.GetAll("الكل");

                string report = "";
                int count = 0;
                decimal totalPaid = 0;

                foreach (Appointment a in all)
                {
                    if (a.PatientId == selectedPatientId)
                    {
                        count++;
                        report += a.AppointmentDate.ToString("yyyy/MM/dd HH:mm") + "  |  " + a.Department +
                                  "  |  " + a.Fee + " ريال  |  " + a.Status + "\n";

                        if (a.Status == "مكتمل")
                            totalPaid += a.Fee;
                    }
                }

                if (count == 0)
                {
                    MessageBox.Show("لا توجد مواعيد لهذا المريض.", "سجل المريض");
                    return;
                }

                report += "\nعدد المواعيد: " + count;
                report += "\nإجمالي المدفوع: " + totalPaid + " ريال";

                MessageBox.Show(report, "سجل المريض: " + txtName.Text, MessageBoxButtons.OK, MessageBoxIcon.Information,
                                MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ");
            }
        }

        private void txtSearchPatient_TextChanged(object sender, EventArgs e)
        {
            LoadPatients();
        }

        // عند الضغط على صف في جدول المرضى: نعرض بياناته في الحقول
        private void dgvPatients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            Patient p = (Patient)dgvPatients.Rows[e.RowIndex].DataBoundItem;
            selectedPatientId = p.PatientId;
            txtName.Text = p.FullName;
            txtPhone.Text = p.Phone;
            cmbGender.Text = p.Gender;
            dtpBirth.Value = p.BirthDate;
        }

        private void ClearPatientFields()
        {
            selectedPatientId = 0;
            txtName.Clear();
            txtPhone.Clear();
            cmbGender.SelectedIndex = 0;
            dtpBirth.Value = DateTime.Today;
        }

        // =========================================================
        //                         المواعيد
        // =========================================================
        private void LoadAppointments()
        {
            try
            {
                List<Appointment> list = appointmentRepo.GetAll(cmbFilterStatus.Text);
                dgvAppointments.DataSource = null;
                dgvAppointments.DataSource = list;
                lblAppCount.Text = "عدد المواعيد: " + list.Count;

                dgvAppointments.Columns["PatientId"].Visible = false;
                dgvAppointments.Columns["AppointmentId"].HeaderText = "رقم الموعد";
                dgvAppointments.Columns["PatientName"].HeaderText = "اسم المريض";
                dgvAppointments.Columns["AppointmentDate"].HeaderText = "التاريخ";
                dgvAppointments.Columns["AppointmentDate"].DefaultCellStyle.Format = "yyyy/MM/dd HH:mm";
                dgvAppointments.Columns["Department"].HeaderText = "القسم";
                dgvAppointments.Columns["Fee"].HeaderText = "الرسوم";
                dgvAppointments.Columns["Status"].HeaderText = "الحالة";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("تعذّر الاتصال بقاعدة البيانات:\n" + ex.Message, "خطأ");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ");
            }
        }

        private void btnAddApp_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbPatient.SelectedValue == null)
                    throw new Exception("يجب اختيار المريض.");

                Appointment a = new Appointment(0, (int)cmbPatient.SelectedValue, dtpAppDate.Value,
                                                cmbDepartment.Text, numFee.Value, cmbStatus.Text);

                // منع تعارض المواعيد
                if (a.Status != "ملغي" && appointmentRepo.HasConflict(a.Department, a.AppointmentDate, 0))
                    throw new Exception("يوجد موعد آخر في قسم " + a.Department + " خلال نصف ساعة من هذا الوقت.\nاختر وقتاً آخر.");

                appointmentRepo.Add(a);

                MessageBox.Show("تم حجز الموعد بنجاح.", "تم");
                ClearAppointmentFields();
                LoadAppointments();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("خطأ في قاعدة البيانات:\n" + ex.Message, "خطأ");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "تنبيه");
            }
        }

        private void btnUpdateApp_Click(object sender, EventArgs e)
        {
            if (selectedAppointmentId == 0)
            {
                MessageBox.Show("اختر موعداً من الجدول أولاً.", "تنبيه");
                return;
            }

            try
            {
                if (cmbPatient.SelectedValue == null)
                    throw new Exception("يجب اختيار المريض.");

                Appointment a = new Appointment(selectedAppointmentId, (int)cmbPatient.SelectedValue, dtpAppDate.Value,
                                                cmbDepartment.Text, numFee.Value, cmbStatus.Text);

                // منع تعارض المواعيد (نستثني الموعد نفسه)
                if (a.Status != "ملغي" && appointmentRepo.HasConflict(a.Department, a.AppointmentDate, selectedAppointmentId))
                    throw new Exception("يوجد موعد آخر في قسم " + a.Department + " خلال نصف ساعة من هذا الوقت.\nاختر وقتاً آخر.");

                appointmentRepo.Update(a);

                MessageBox.Show("تم تعديل الموعد بنجاح.", "تم");
                ClearAppointmentFields();
                LoadAppointments();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("خطأ في قاعدة البيانات:\n" + ex.Message, "خطأ");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "تنبيه");
            }
        }

        private void btnDeleteApp_Click(object sender, EventArgs e)
        {
            if (selectedAppointmentId == 0)
            {
                MessageBox.Show("اختر موعداً من الجدول أولاً.", "تنبيه");
                return;
            }

            DialogResult answer = MessageBox.Show("هل أنت متأكد من حذف الموعد؟", "تأكيد", MessageBoxButtons.YesNo);
            if (answer != DialogResult.Yes)
                return;

            try
            {
                appointmentRepo.Delete(selectedAppointmentId);

                MessageBox.Show("تم حذف الموعد بنجاح.", "تم");
                ClearAppointmentFields();
                LoadAppointments();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ");
            }
        }

        private void btnClearApp_Click(object sender, EventArgs e)
        {
            ClearAppointmentFields();
        }

        private void cmbFilterStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAppointments();
        }

        // عند الضغط على صف في جدول المواعيد
        private void dgvAppointments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            Appointment a = (Appointment)dgvAppointments.Rows[e.RowIndex].DataBoundItem;
            selectedAppointmentId = a.AppointmentId;
            cmbPatient.SelectedValue = a.PatientId;
            dtpAppDate.Value = a.AppointmentDate;
            cmbDepartment.Text = a.Department;
            numFee.Value = a.Fee;
            cmbStatus.Text = a.Status;
        }

        // تلوين صفوف المواعيد حسب الحالة
        private void dgvAppointments_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvAppointments.Rows)
            {
                Appointment a = (Appointment)row.DataBoundItem;

                if (a.Status == "مكتمل")
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                else if (a.Status == "ملغي")
                    row.DefaultCellStyle.BackColor = Color.LightPink;
                else
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
            }
        }

        private void ClearAppointmentFields()
        {
            selectedAppointmentId = 0;
            cmbPatient.SelectedIndex = -1;
            dtpAppDate.Value = DateTime.Now;
            cmbDepartment.SelectedIndex = 0;
            numFee.Value = 250;
            cmbStatus.SelectedIndex = 0;
        }

        // =========================================================
        //                       الإحصائيات
        // =========================================================
        private void btnRefreshStats_Click(object sender, EventArgs e)
        {
            LoadStatistics();
        }

        private void LoadStatistics()
        {
            try
            {
                List<Patient> patients = patientRepo.GetAll("");
                List<Appointment> appointments = appointmentRepo.GetAll("الكل");
                ClinicStatistics stats = new ClinicStatistics(appointments, patients);

                flpStats.Controls.Clear();
                AddStatCard("عدد المرضى", stats.TotalPatients().ToString(), Color.RoyalBlue);
                AddStatCard("إجمالي المواعيد", stats.TotalAppointments().ToString(), Color.SlateBlue);
                AddStatCard("مواعيد مكتملة", stats.CountByStatus("مكتمل").ToString(), Color.SeaGreen);
                AddStatCard("مواعيد قادمة", stats.UpcomingAppointments().ToString(), Color.DarkOrange);
                AddStatCard("إجمالي الإيرادات", stats.TotalRevenue() + " ريال", Color.Teal);
                AddStatCard("متوسط رسوم الكشف", stats.AverageFee() + " ريال", Color.SteelBlue);
                AddStatCard("أعلى رسوم كشف", stats.MaxFee() + " ريال", Color.MediumPurple);
                AddStatCard("نسبة الإلغاء", stats.CancellationRate() + " %", Color.IndianRed);
                AddStatCard("القسم الأكثر زيارة", stats.MostVisitedDepartment(), Color.PaleVioletRed);
                AddStatCard("متوسط أعمار المرضى", stats.AveragePatientAge() + " سنة", Color.SlateGray);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ");
            }
        }

        // إنشاء بطاقة إحصائية
        private void AddStatCard(string title, string value, Color color)
        {
            Panel card = new Panel();
            card.Size = new Size(225, 115);
            card.BackColor = color;
            card.Margin = new Padding(8);

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(10, 12);
            lblTitle.Size = new Size(205, 25);

            Label lblValue = new Label();
            lblValue.Text = value;
            lblValue.ForeColor = Color.White;
            lblValue.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblValue.Location = new Point(10, 45);
            lblValue.Size = new Size(205, 55);

            card.Controls.Add(lblTitle);
            card.Controls.Add(lblValue);
            flpStats.Controls.Add(card);
        }

        // =========================================================
        private void RefreshAll()
        {
            LoadPatients();
            LoadPatientsCombo();
            LoadAppointments();
        }
    }
}
