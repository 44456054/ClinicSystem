namespace ClinicSystem
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabPatients = new System.Windows.Forms.TabPage();
            this.tabAppointments = new System.Windows.Forms.TabPage();
            this.tabStats = new System.Windows.Forms.TabPage();

            this.grpPatient = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblGender = new System.Windows.Forms.Label();
            this.cmbGender = new System.Windows.Forms.ComboBox();
            this.lblBirth = new System.Windows.Forms.Label();
            this.dtpBirth = new System.Windows.Forms.DateTimePicker();
            this.btnAddPatient = new System.Windows.Forms.Button();
            this.btnUpdatePatient = new System.Windows.Forms.Button();
            this.btnDeletePatient = new System.Windows.Forms.Button();
            this.btnClearPatient = new System.Windows.Forms.Button();
            this.btnPatientHistory = new System.Windows.Forms.Button();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearchPatient = new System.Windows.Forms.TextBox();
            this.lblPatientCount = new System.Windows.Forms.Label();
            this.dgvPatients = new System.Windows.Forms.DataGridView();

            this.grpAppointment = new System.Windows.Forms.GroupBox();
            this.lblPatient = new System.Windows.Forms.Label();
            this.cmbPatient = new System.Windows.Forms.ComboBox();
            this.lblAppDate = new System.Windows.Forms.Label();
            this.dtpAppDate = new System.Windows.Forms.DateTimePicker();
            this.lblDept = new System.Windows.Forms.Label();
            this.cmbDepartment = new System.Windows.Forms.ComboBox();
            this.lblFee = new System.Windows.Forms.Label();
            this.numFee = new System.Windows.Forms.NumericUpDown();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnAddApp = new System.Windows.Forms.Button();
            this.btnUpdateApp = new System.Windows.Forms.Button();
            this.btnDeleteApp = new System.Windows.Forms.Button();
            this.btnClearApp = new System.Windows.Forms.Button();
            this.lblFilter = new System.Windows.Forms.Label();
            this.cmbFilterStatus = new System.Windows.Forms.ComboBox();
            this.lblAppCount = new System.Windows.Forms.Label();
            this.dgvAppointments = new System.Windows.Forms.DataGridView();

            this.btnRefreshStats = new System.Windows.Forms.Button();
            this.flpStats = new System.Windows.Forms.FlowLayoutPanel();

            this.tabMain.SuspendLayout();
            this.tabPatients.SuspendLayout();
            this.tabAppointments.SuspendLayout();
            this.tabStats.SuspendLayout();
            this.grpPatient.SuspendLayout();
            this.grpAppointment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatients)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFee)).BeginInit();
            this.SuspendLayout();

            // ================= tabMain =================
            this.tabMain.Controls.Add(this.tabPatients);
            this.tabMain.Controls.Add(this.tabAppointments);
            this.tabMain.Controls.Add(this.tabStats);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Location = new System.Drawing.Point(0, 0);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(1000, 650);
            this.tabMain.TabIndex = 0;
            this.tabMain.SelectedIndexChanged += new System.EventHandler(this.tabMain_SelectedIndexChanged);

            // ================= tabPatients =================
            this.tabPatients.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabPatients.Controls.Add(this.grpPatient);
            this.tabPatients.Controls.Add(this.lblSearch);
            this.tabPatients.Controls.Add(this.txtSearchPatient);
            this.tabPatients.Controls.Add(this.lblPatientCount);
            this.tabPatients.Controls.Add(this.dgvPatients);
            this.tabPatients.Location = new System.Drawing.Point(4, 30);
            this.tabPatients.Name = "tabPatients";
            this.tabPatients.Padding = new System.Windows.Forms.Padding(3);
            this.tabPatients.Size = new System.Drawing.Size(992, 616);
            this.tabPatients.TabIndex = 0;
            this.tabPatients.Text = "المرضى";

            // ----- grpPatient -----
            this.grpPatient.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.grpPatient.Controls.Add(this.lblName);
            this.grpPatient.Controls.Add(this.txtName);
            this.grpPatient.Controls.Add(this.lblPhone);
            this.grpPatient.Controls.Add(this.txtPhone);
            this.grpPatient.Controls.Add(this.lblGender);
            this.grpPatient.Controls.Add(this.cmbGender);
            this.grpPatient.Controls.Add(this.lblBirth);
            this.grpPatient.Controls.Add(this.dtpBirth);
            this.grpPatient.Controls.Add(this.btnAddPatient);
            this.grpPatient.Controls.Add(this.btnUpdatePatient);
            this.grpPatient.Controls.Add(this.btnDeletePatient);
            this.grpPatient.Controls.Add(this.btnClearPatient);
            this.grpPatient.Controls.Add(this.btnPatientHistory);
            this.grpPatient.Location = new System.Drawing.Point(660, 10);
            this.grpPatient.Name = "grpPatient";
            this.grpPatient.Size = new System.Drawing.Size(320, 440);
            this.grpPatient.TabIndex = 0;
            this.grpPatient.TabStop = false;
            this.grpPatient.Text = "بيانات المريض";

            this.lblName.Location = new System.Drawing.Point(25, 30);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(270, 22);
            this.lblName.Text = "الاسم الكامل:";

            this.txtName.Location = new System.Drawing.Point(25, 54);
            this.txtName.MaxLength = 100;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(270, 29);
            this.txtName.TabIndex = 1;

            this.lblPhone.Location = new System.Drawing.Point(25, 92);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(270, 22);
            this.lblPhone.Text = "رقم الجوال (05xxxxxxxx):";

            this.txtPhone.Location = new System.Drawing.Point(25, 116);
            this.txtPhone.MaxLength = 10;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(270, 29);
            this.txtPhone.TabIndex = 2;

            this.lblGender.Location = new System.Drawing.Point(25, 154);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(270, 22);
            this.lblGender.Text = "الجنس:";

            this.cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGender.Location = new System.Drawing.Point(25, 178);
            this.cmbGender.Name = "cmbGender";
            this.cmbGender.Size = new System.Drawing.Size(270, 29);
            this.cmbGender.TabIndex = 3;

            this.lblBirth.Location = new System.Drawing.Point(25, 216);
            this.lblBirth.Name = "lblBirth";
            this.lblBirth.Size = new System.Drawing.Size(270, 22);
            this.lblBirth.Text = "تاريخ الميلاد:";

            this.dtpBirth.CustomFormat = "yyyy/MM/dd";
            this.dtpBirth.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBirth.Location = new System.Drawing.Point(25, 240);
            this.dtpBirth.Name = "dtpBirth";
            this.dtpBirth.Size = new System.Drawing.Size(270, 29);
            this.dtpBirth.TabIndex = 4;

            this.btnAddPatient.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnAddPatient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddPatient.ForeColor = System.Drawing.Color.White;
            this.btnAddPatient.Location = new System.Drawing.Point(160, 290);
            this.btnAddPatient.Name = "btnAddPatient";
            this.btnAddPatient.Size = new System.Drawing.Size(130, 38);
            this.btnAddPatient.TabIndex = 5;
            this.btnAddPatient.Text = "إضافة";
            this.btnAddPatient.UseVisualStyleBackColor = false;
            this.btnAddPatient.Click += new System.EventHandler(this.btnAddPatient_Click);

            this.btnUpdatePatient.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnUpdatePatient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdatePatient.ForeColor = System.Drawing.Color.White;
            this.btnUpdatePatient.Location = new System.Drawing.Point(25, 290);
            this.btnUpdatePatient.Name = "btnUpdatePatient";
            this.btnUpdatePatient.Size = new System.Drawing.Size(130, 38);
            this.btnUpdatePatient.TabIndex = 6;
            this.btnUpdatePatient.Text = "تعديل";
            this.btnUpdatePatient.UseVisualStyleBackColor = false;
            this.btnUpdatePatient.Click += new System.EventHandler(this.btnUpdatePatient_Click);

            this.btnDeletePatient.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnDeletePatient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeletePatient.ForeColor = System.Drawing.Color.White;
            this.btnDeletePatient.Location = new System.Drawing.Point(160, 336);
            this.btnDeletePatient.Name = "btnDeletePatient";
            this.btnDeletePatient.Size = new System.Drawing.Size(130, 38);
            this.btnDeletePatient.TabIndex = 7;
            this.btnDeletePatient.Text = "حذف";
            this.btnDeletePatient.UseVisualStyleBackColor = false;
            this.btnDeletePatient.Click += new System.EventHandler(this.btnDeletePatient_Click);

            this.btnClearPatient.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnClearPatient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearPatient.ForeColor = System.Drawing.Color.White;
            this.btnClearPatient.Location = new System.Drawing.Point(25, 336);
            this.btnClearPatient.Name = "btnClearPatient";
            this.btnClearPatient.Size = new System.Drawing.Size(130, 38);
            this.btnClearPatient.TabIndex = 8;
            this.btnClearPatient.Text = "مسح الحقول";
            this.btnClearPatient.UseVisualStyleBackColor = false;
            this.btnClearPatient.Click += new System.EventHandler(this.btnClearPatient_Click);

            this.btnPatientHistory.BackColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.btnPatientHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPatientHistory.ForeColor = System.Drawing.Color.White;
            this.btnPatientHistory.Location = new System.Drawing.Point(25, 382);
            this.btnPatientHistory.Name = "btnPatientHistory";
            this.btnPatientHistory.Size = new System.Drawing.Size(265, 38);
            this.btnPatientHistory.TabIndex = 9;
            this.btnPatientHistory.Text = "سجل المريض";
            this.btnPatientHistory.UseVisualStyleBackColor = false;
            this.btnPatientHistory.Click += new System.EventHandler(this.btnPatientHistory_Click);

            // ----- البحث -----
            this.lblSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSearch.Location = new System.Drawing.Point(560, 14);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(85, 22);
            this.lblSearch.Text = "بحث:";

            this.txtSearchPatient.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearchPatient.Location = new System.Drawing.Point(300, 10);
            this.txtSearchPatient.Name = "txtSearchPatient";
            this.txtSearchPatient.PlaceholderText = "الاسم أو رقم الجوال";
            this.txtSearchPatient.Size = new System.Drawing.Size(255, 29);
            this.txtSearchPatient.TabIndex = 9;
            this.txtSearchPatient.TextChanged += new System.EventHandler(this.txtSearchPatient_TextChanged);

            this.lblPatientCount.Location = new System.Drawing.Point(10, 14);
            this.lblPatientCount.Name = "lblPatientCount";
            this.lblPatientCount.Size = new System.Drawing.Size(250, 22);
            this.lblPatientCount.Text = "عدد المرضى: 0";

            // ----- dgvPatients -----
            this.dgvPatients.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPatients.AllowUserToAddRows = false;
            this.dgvPatients.AllowUserToDeleteRows = false;
            this.dgvPatients.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPatients.BackgroundColor = System.Drawing.Color.White;
            this.dgvPatients.Location = new System.Drawing.Point(10, 48);
            this.dgvPatients.MultiSelect = false;
            this.dgvPatients.Name = "dgvPatients";
            this.dgvPatients.ReadOnly = true;
            this.dgvPatients.RowHeadersVisible = false;
            this.dgvPatients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPatients.Size = new System.Drawing.Size(635, 555);
            this.dgvPatients.TabIndex = 10;
            this.dgvPatients.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPatients_CellClick);

            // ================= tabAppointments =================
            this.tabAppointments.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabAppointments.Controls.Add(this.grpAppointment);
            this.tabAppointments.Controls.Add(this.lblFilter);
            this.tabAppointments.Controls.Add(this.cmbFilterStatus);
            this.tabAppointments.Controls.Add(this.lblAppCount);
            this.tabAppointments.Controls.Add(this.dgvAppointments);
            this.tabAppointments.Location = new System.Drawing.Point(4, 30);
            this.tabAppointments.Name = "tabAppointments";
            this.tabAppointments.Padding = new System.Windows.Forms.Padding(3);
            this.tabAppointments.Size = new System.Drawing.Size(992, 616);
            this.tabAppointments.TabIndex = 1;
            this.tabAppointments.Text = "المواعيد";

            // ----- grpAppointment -----
            this.grpAppointment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.grpAppointment.Controls.Add(this.lblPatient);
            this.grpAppointment.Controls.Add(this.cmbPatient);
            this.grpAppointment.Controls.Add(this.lblAppDate);
            this.grpAppointment.Controls.Add(this.dtpAppDate);
            this.grpAppointment.Controls.Add(this.lblDept);
            this.grpAppointment.Controls.Add(this.cmbDepartment);
            this.grpAppointment.Controls.Add(this.lblFee);
            this.grpAppointment.Controls.Add(this.numFee);
            this.grpAppointment.Controls.Add(this.lblStatus);
            this.grpAppointment.Controls.Add(this.cmbStatus);
            this.grpAppointment.Controls.Add(this.btnAddApp);
            this.grpAppointment.Controls.Add(this.btnUpdateApp);
            this.grpAppointment.Controls.Add(this.btnDeleteApp);
            this.grpAppointment.Controls.Add(this.btnClearApp);
            this.grpAppointment.Location = new System.Drawing.Point(660, 10);
            this.grpAppointment.Name = "grpAppointment";
            this.grpAppointment.Size = new System.Drawing.Size(320, 450);
            this.grpAppointment.TabIndex = 0;
            this.grpAppointment.TabStop = false;
            this.grpAppointment.Text = "بيانات الموعد";

            this.lblPatient.Location = new System.Drawing.Point(25, 30);
            this.lblPatient.Name = "lblPatient";
            this.lblPatient.Size = new System.Drawing.Size(270, 22);
            this.lblPatient.Text = "المريض:";

            this.cmbPatient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPatient.Location = new System.Drawing.Point(25, 54);
            this.cmbPatient.Name = "cmbPatient";
            this.cmbPatient.Size = new System.Drawing.Size(270, 29);
            this.cmbPatient.TabIndex = 1;

            this.lblAppDate.Location = new System.Drawing.Point(25, 92);
            this.lblAppDate.Name = "lblAppDate";
            this.lblAppDate.Size = new System.Drawing.Size(270, 22);
            this.lblAppDate.Text = "تاريخ ووقت الموعد:";

            this.dtpAppDate.CustomFormat = "yyyy/MM/dd  HH:mm";
            this.dtpAppDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpAppDate.Location = new System.Drawing.Point(25, 116);
            this.dtpAppDate.Name = "dtpAppDate";
            this.dtpAppDate.Size = new System.Drawing.Size(270, 29);
            this.dtpAppDate.TabIndex = 2;

            this.lblDept.Location = new System.Drawing.Point(25, 154);
            this.lblDept.Name = "lblDept";
            this.lblDept.Size = new System.Drawing.Size(270, 22);
            this.lblDept.Text = "القسم:";

            this.cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepartment.Location = new System.Drawing.Point(25, 178);
            this.cmbDepartment.Name = "cmbDepartment";
            this.cmbDepartment.Size = new System.Drawing.Size(270, 29);
            this.cmbDepartment.TabIndex = 3;

            this.lblFee.Location = new System.Drawing.Point(25, 216);
            this.lblFee.Name = "lblFee";
            this.lblFee.Size = new System.Drawing.Size(270, 22);
            this.lblFee.Text = "رسوم الكشف (ريال):";

            this.numFee.DecimalPlaces = 2;
            this.numFee.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            this.numFee.Location = new System.Drawing.Point(25, 240);
            this.numFee.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numFee.Name = "numFee";
            this.numFee.Size = new System.Drawing.Size(270, 29);
            this.numFee.TabIndex = 4;
            this.numFee.Value = new decimal(new int[] { 250, 0, 0, 0 });

            this.lblStatus.Location = new System.Drawing.Point(25, 278);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(270, 22);
            this.lblStatus.Text = "حالة الموعد:";

            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Location = new System.Drawing.Point(25, 302);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(270, 29);
            this.cmbStatus.TabIndex = 5;

            this.btnAddApp.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnAddApp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddApp.ForeColor = System.Drawing.Color.White;
            this.btnAddApp.Location = new System.Drawing.Point(160, 350);
            this.btnAddApp.Name = "btnAddApp";
            this.btnAddApp.Size = new System.Drawing.Size(130, 38);
            this.btnAddApp.TabIndex = 6;
            this.btnAddApp.Text = "حجز موعد";
            this.btnAddApp.UseVisualStyleBackColor = false;
            this.btnAddApp.Click += new System.EventHandler(this.btnAddApp_Click);

            this.btnUpdateApp.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnUpdateApp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateApp.ForeColor = System.Drawing.Color.White;
            this.btnUpdateApp.Location = new System.Drawing.Point(25, 350);
            this.btnUpdateApp.Name = "btnUpdateApp";
            this.btnUpdateApp.Size = new System.Drawing.Size(130, 38);
            this.btnUpdateApp.TabIndex = 7;
            this.btnUpdateApp.Text = "تعديل";
            this.btnUpdateApp.UseVisualStyleBackColor = false;
            this.btnUpdateApp.Click += new System.EventHandler(this.btnUpdateApp_Click);

            this.btnDeleteApp.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnDeleteApp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteApp.ForeColor = System.Drawing.Color.White;
            this.btnDeleteApp.Location = new System.Drawing.Point(160, 396);
            this.btnDeleteApp.Name = "btnDeleteApp";
            this.btnDeleteApp.Size = new System.Drawing.Size(130, 38);
            this.btnDeleteApp.TabIndex = 8;
            this.btnDeleteApp.Text = "حذف";
            this.btnDeleteApp.UseVisualStyleBackColor = false;
            this.btnDeleteApp.Click += new System.EventHandler(this.btnDeleteApp_Click);

            this.btnClearApp.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnClearApp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearApp.ForeColor = System.Drawing.Color.White;
            this.btnClearApp.Location = new System.Drawing.Point(25, 396);
            this.btnClearApp.Name = "btnClearApp";
            this.btnClearApp.Size = new System.Drawing.Size(130, 38);
            this.btnClearApp.TabIndex = 9;
            this.btnClearApp.Text = "مسح الحقول";
            this.btnClearApp.UseVisualStyleBackColor = false;
            this.btnClearApp.Click += new System.EventHandler(this.btnClearApp_Click);

            // ----- الفلترة -----
            this.lblFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFilter.Location = new System.Drawing.Point(530, 14);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(115, 22);
            this.lblFilter.Text = "عرض حسب الحالة:";

            this.cmbFilterStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterStatus.Location = new System.Drawing.Point(360, 10);
            this.cmbFilterStatus.Name = "cmbFilterStatus";
            this.cmbFilterStatus.Size = new System.Drawing.Size(165, 29);
            this.cmbFilterStatus.TabIndex = 10;
            this.cmbFilterStatus.SelectedIndexChanged += new System.EventHandler(this.cmbFilterStatus_SelectedIndexChanged);

            this.lblAppCount.Location = new System.Drawing.Point(10, 14);
            this.lblAppCount.Name = "lblAppCount";
            this.lblAppCount.Size = new System.Drawing.Size(250, 22);
            this.lblAppCount.Text = "عدد المواعيد: 0";

            // ----- dgvAppointments -----
            this.dgvAppointments.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAppointments.AllowUserToAddRows = false;
            this.dgvAppointments.AllowUserToDeleteRows = false;
            this.dgvAppointments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAppointments.BackgroundColor = System.Drawing.Color.White;
            this.dgvAppointments.Location = new System.Drawing.Point(10, 48);
            this.dgvAppointments.MultiSelect = false;
            this.dgvAppointments.Name = "dgvAppointments";
            this.dgvAppointments.ReadOnly = true;
            this.dgvAppointments.RowHeadersVisible = false;
            this.dgvAppointments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAppointments.Size = new System.Drawing.Size(635, 555);
            this.dgvAppointments.TabIndex = 11;
            this.dgvAppointments.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAppointments_CellClick);
            this.dgvAppointments.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvAppointments_DataBindingComplete);

            // ================= tabStats =================
            this.tabStats.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabStats.Controls.Add(this.btnRefreshStats);
            this.tabStats.Controls.Add(this.flpStats);
            this.tabStats.Location = new System.Drawing.Point(4, 30);
            this.tabStats.Name = "tabStats";
            this.tabStats.Padding = new System.Windows.Forms.Padding(3);
            this.tabStats.Size = new System.Drawing.Size(992, 616);
            this.tabStats.TabIndex = 2;
            this.tabStats.Text = "الإحصائيات";

            this.btnRefreshStats.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefreshStats.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnRefreshStats.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshStats.ForeColor = System.Drawing.Color.White;
            this.btnRefreshStats.Location = new System.Drawing.Point(780, 12);
            this.btnRefreshStats.Name = "btnRefreshStats";
            this.btnRefreshStats.Size = new System.Drawing.Size(200, 40);
            this.btnRefreshStats.TabIndex = 0;
            this.btnRefreshStats.Text = "تحديث الإحصائيات";
            this.btnRefreshStats.UseVisualStyleBackColor = false;
            this.btnRefreshStats.Click += new System.EventHandler(this.btnRefreshStats_Click);

            this.flpStats.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.flpStats.AutoScroll = true;
            this.flpStats.Location = new System.Drawing.Point(10, 65);
            this.flpStats.Name = "flpStats";
            this.flpStats.Size = new System.Drawing.Size(970, 540);
            this.flpStats.TabIndex = 1;

            // ================= MainForm =================
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.tabMain);
            this.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.MinimumSize = new System.Drawing.Size(1016, 689);
            this.Name = "MainForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "نظام إدارة العيادة";
            this.Load += new System.EventHandler(this.MainForm_Load);

            this.tabMain.ResumeLayout(false);
            this.tabPatients.ResumeLayout(false);
            this.tabPatients.PerformLayout();
            this.tabAppointments.ResumeLayout(false);
            this.tabStats.ResumeLayout(false);
            this.grpPatient.ResumeLayout(false);
            this.grpPatient.PerformLayout();
            this.grpAppointment.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatients)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFee)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabPatients;
        private System.Windows.Forms.TabPage tabAppointments;
        private System.Windows.Forms.TabPage tabStats;

        private System.Windows.Forms.GroupBox grpPatient;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.ComboBox cmbGender;
        private System.Windows.Forms.Label lblBirth;
        private System.Windows.Forms.DateTimePicker dtpBirth;
        private System.Windows.Forms.Button btnAddPatient;
        private System.Windows.Forms.Button btnUpdatePatient;
        private System.Windows.Forms.Button btnDeletePatient;
        private System.Windows.Forms.Button btnClearPatient;
        private System.Windows.Forms.Button btnPatientHistory;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearchPatient;
        private System.Windows.Forms.Label lblPatientCount;
        private System.Windows.Forms.DataGridView dgvPatients;

        private System.Windows.Forms.GroupBox grpAppointment;
        private System.Windows.Forms.Label lblPatient;
        private System.Windows.Forms.ComboBox cmbPatient;
        private System.Windows.Forms.Label lblAppDate;
        private System.Windows.Forms.DateTimePicker dtpAppDate;
        private System.Windows.Forms.Label lblDept;
        private System.Windows.Forms.ComboBox cmbDepartment;
        private System.Windows.Forms.Label lblFee;
        private System.Windows.Forms.NumericUpDown numFee;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnAddApp;
        private System.Windows.Forms.Button btnUpdateApp;
        private System.Windows.Forms.Button btnDeleteApp;
        private System.Windows.Forms.Button btnClearApp;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.ComboBox cmbFilterStatus;
        private System.Windows.Forms.Label lblAppCount;
        private System.Windows.Forms.DataGridView dgvAppointments;

        private System.Windows.Forms.Button btnRefreshStats;
        private System.Windows.Forms.FlowLayoutPanel flpStats;
    }
}
