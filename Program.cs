using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace StudentManagementApp
{
    public class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    #region Data Models
    public class Student
    {
        public string StudentId { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string FullName => $"{FirstName} {LastName}";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public DateTime DateOfBirth { get; set; } = DateTime.Now.AddYears(-18);
        public string Address { get; set; } = "";
        public string Department { get; set; } = "";
        public DateTime EnrollmentDate { get; set; } = DateTime.Now;
    }

    public class Course
    {
        public string CourseCode { get; set; } = "";
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public int Credits { get; set; } = 3;
        public string Department { get; set; } = "";
        public string Instructor { get; set; } = "";
        public string Schedule { get; set; } = "";
    }

    public class Enrollment
    {
        public string StudentId { get; set; } = "";
        public string StudentName { get; set; } = "";
        public string CourseCode { get; set; } = "";
        public string CourseTitle { get; set; } = "";
        public string Grade { get; set; } = ""; // Removed EnrollmentDate field
    }
    #endregion

    #region Grade Form (Popup)
    public class GradeForm : Form
    {
        public string Grade { get; private set; } = "";
        private ComboBox cmbGrade;
        private Button btnOK, btnCancel;

        public GradeForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Assign Grade";
            this.Size = new Size(300, 200);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(50, 50, 60);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            Label lblTitle = new Label();
            lblTitle.Text = "Select Grade:";
            lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 30);
            lblTitle.AutoSize = true;

            cmbGrade = new ComboBox();
            cmbGrade.Location = new Point(20, 70);
            cmbGrade.Size = new Size(240, 30);
            cmbGrade.Items.AddRange(new string[] { "A", "A-", "B+", "B", "B-", "C+", "C", "C-", "D", "F", "Pending" });
            cmbGrade.SelectedIndex = 10; // Default to "Pending"
            cmbGrade.Font = new Font("Segoe UI", 12);
            cmbGrade.DropDownStyle = ComboBoxStyle.DropDownList;

            btnOK = new Button();
            btnOK.Text = "OK";
            btnOK.Location = new Point(20, 120);
            btnOK.Size = new Size(100, 35);
            btnOK.BackColor = Color.FromArgb(76, 175, 80);
            btnOK.ForeColor = Color.White;
            btnOK.FlatStyle = FlatStyle.Flat;
            btnOK.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnOK.DialogResult = DialogResult.OK;
            btnOK.Click += BtnOK_Click;

            btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(140, 120);
            btnCancel.Size = new Size(100, 35);
            btnCancel.BackColor = Color.FromArgb(244, 67, 54);
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnCancel.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[] { lblTitle, cmbGrade, btnOK, btnCancel });
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            Grade = cmbGrade.SelectedItem.ToString();
        }
    }
    #endregion

    #region Main Application Form
    public class MainForm : Form
    {
        // Data Storage
        private List<Student> students = new List<Student>();
        private List<Course> courses = new List<Course>();
        private List<Enrollment> enrollments = new List<Enrollment>();

        // UI Controls
        private TabControl tabControl;
        private DataGridView dgvStudents, dgvCourses, dgvEnrollments;
        private TextBox txtSearch;

        // Dashboard Controls
        private Label lblTotalStudents, lblTotalCourses, lblTotalEnrollments, lblRecentActivity;

        // Form Controls
        private TextBox txtStudentId, txtFirstName, txtLastName, txtEmail, txtPhone, txtAddress;
        private TextBox txtCourseCode, txtCourseTitle, txtDescription, txtInstructor, txtSchedule;
        private ComboBox cmbDepartment, cmbCourseDepartment, cmbEnrollStudent, cmbEnrollCourse;
        private DateTimePicker dtpDOB;
        private NumericUpDown nudCredits;
        private Button btnAddStudent, btnUpdateStudent, btnDeleteStudent, btnClearStudent;
        private Button btnAddCourse, btnUpdateCourse, btnDeleteCourse, btnClearCourse;
        private Button btnEnroll, btnAssignGrade, btnExportData, btnImportData, btnRemoveEnrollment;

        // Files
        private const string StudentsFile = "students.json";
        private const string CoursesFile = "courses.json";
        private const string EnrollmentsFile = "enrollments.json";

        public MainForm()
        {
            InitializeComponent();
            LoadData();
            UpdateDashboard();
            ApplyModernTheme();
        }

        private void InitializeComponent()
        {
            // Main Form
            this.Text = "📚 Student Management System - All-in-One";
            this.Size = new Size(1300, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(25, 25, 35);
            this.Font = new Font("Segoe UI", 10);

            // Create Tab Control
            tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;
            tabControl.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            tabControl.SelectedIndexChanged += TabControl_SelectedIndexChanged;

            // Create Tabs
            tabControl.TabPages.Add("📊 Dashboard");
            tabControl.TabPages.Add("👨‍🎓 Students");
            tabControl.TabPages.Add("📖 Courses");
            tabControl.TabPages.Add("📝 Enrollments");

            // Build each tab
            BuildDashboardTab();
            BuildStudentsTab();
            BuildCoursesTab();
            BuildEnrollmentsTab();

            // Search Bar
            Panel searchPanel = new Panel();
            searchPanel.Dock = DockStyle.Top;
            searchPanel.Height = 50;
            searchPanel.BackColor = Color.FromArgb(40, 40, 50);
            searchPanel.Padding = new Padding(10);

            txtSearch = new TextBox();
            txtSearch.PlaceholderText = "🔍 Search students, courses, or enrollments...";
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.BackColor = Color.FromArgb(60, 60, 70);
            txtSearch.ForeColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 11);
            txtSearch.TextChanged += TxtSearch_TextChanged;

            searchPanel.Controls.Add(txtSearch);

            // Add controls to form
            this.Controls.Add(tabControl);
            this.Controls.Add(searchPanel);
        }

        private void BuildDashboardTab()
        {
            TabPage dashboardTab = tabControl.TabPages[0];
            dashboardTab.BackColor = Color.FromArgb(30, 30, 40);

            // Title
            Label title = new Label();
            title.Text = "📊 Student Management Dashboard";
            title.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.Dock = DockStyle.Top;
            title.Height = 80;
            title.TextAlign = ContentAlignment.MiddleCenter;

            // Stats Panel
            Panel statsPanel = new Panel();
            statsPanel.Dock = DockStyle.Top;
            statsPanel.Height = 150;
            statsPanel.Padding = new Padding(20);

            // Create 4 stat cards horizontally
            TableLayoutPanel statsGrid = new TableLayoutPanel();
            statsGrid.Dock = DockStyle.Fill;
            statsGrid.ColumnCount = 4;
            statsGrid.RowCount = 1;
            statsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            statsGrid.Controls.Add(CreateStatCard("Total Students", "0", Color.FromArgb(86, 198, 249)), 0, 0);
            statsGrid.Controls.Add(CreateStatCard("Total Courses", "0", Color.FromArgb(119, 221, 119)), 1, 0);
            statsGrid.Controls.Add(CreateStatCard("Enrollments", "0", Color.FromArgb(255, 179, 71)), 2, 0);
            statsGrid.Controls.Add(CreateStatCard("Departments", "6", Color.FromArgb(255, 105, 97)), 3, 0);

            // Recent Activity Panel
            Panel activityPanel = new Panel();
            activityPanel.Dock = DockStyle.Fill;
            activityPanel.Padding = new Padding(20);
            activityPanel.BackColor = Color.FromArgb(40, 40, 50);

            Label activityTitle = new Label();
            activityTitle.Text = "📋 Recent Activity";
            activityTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            activityTitle.ForeColor = Color.White;
            activityTitle.Location = new Point(20, 20);
            activityTitle.AutoSize = true;

            lblRecentActivity = new Label();
            lblRecentActivity.Text = "No recent activity";
            lblRecentActivity.Font = new Font("Segoe UI", 11);
            lblRecentActivity.ForeColor = Color.LightGray;
            lblRecentActivity.Location = new Point(20, 60);
            lblRecentActivity.Size = new Size(1200, 200);
            lblRecentActivity.AutoSize = false;

            // Action Buttons
            Panel buttonPanel = new Panel();
            buttonPanel.Dock = DockStyle.Bottom;
            buttonPanel.Height = 70;
            buttonPanel.BackColor = Color.FromArgb(50, 50, 60);

            btnExportData = CreateDashboardButton("📤 Export All Data", 20, Color.FromArgb(86, 198, 249));
            btnImportData = CreateDashboardButton("📥 Import Data", 200, Color.FromArgb(119, 221, 119));
            btnExportData.Click += BtnExportData_Click;
            btnImportData.Click += BtnImportData_Click;

            buttonPanel.Controls.Add(btnExportData);
            buttonPanel.Controls.Add(btnImportData);

            activityPanel.Controls.Add(activityTitle);
            activityPanel.Controls.Add(lblRecentActivity);

            statsPanel.Controls.Add(statsGrid);

            dashboardTab.Controls.Add(title);
            dashboardTab.Controls.Add(statsPanel);
            dashboardTab.Controls.Add(activityPanel);
            dashboardTab.Controls.Add(buttonPanel);
        }

        private Panel CreateStatCard(string title, string value, Color color)
        {
            Panel card = new Panel();
            card.BackColor = Color.FromArgb(50, 50, 60);
            card.Padding = new Padding(15);
            card.Margin = new Padding(10);
            card.BorderStyle = BorderStyle.FixedSingle;

            Label titleLabel = new Label();
            titleLabel.Text = title;
            titleLabel.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            titleLabel.ForeColor = Color.LightGray;
            titleLabel.Location = new Point(15, 15);
            titleLabel.AutoSize = true;

            Label valueLabel = new Label();
            valueLabel.Name = "lbl" + title.Replace(" ", "");
            valueLabel.Text = value;
            valueLabel.Font = new Font("Segoe UI", 28, FontStyle.Bold);
            valueLabel.ForeColor = color;
            valueLabel.Location = new Point(15, 45);
            valueLabel.AutoSize = true;

            card.Controls.Add(titleLabel);
            card.Controls.Add(valueLabel);

            return card;
        }

        private Button CreateDashboardButton(string text, int x, Color color)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, 15),
                Size = new Size(180, 40),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private void BuildStudentsTab()
        {
            TabPage studentsTab = tabControl.TabPages[1];

            SplitContainer splitContainer = new SplitContainer();
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Orientation = Orientation.Vertical;
            splitContainer.SplitterDistance = 350;

            // Left Panel - Student Form
            Panel formPanel = new Panel();
            formPanel.Dock = DockStyle.Fill;
            formPanel.Padding = new Padding(20);
            formPanel.BackColor = Color.FromArgb(40, 40, 50);

            Label formTitle = new Label();
            formTitle.Text = "👨‍🎓 Student Information";
            formTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            formTitle.ForeColor = Color.White;
            formTitle.Location = new Point(20, 20);
            formTitle.AutoSize = true;

            int y = 60;
            int labelWidth = 120;
            int controlWidth = 250;

            // Create form controls
            txtStudentId = CreateLabeledTextBox(formPanel, "Student ID:", ref y, labelWidth, controlWidth);
            txtFirstName = CreateLabeledTextBox(formPanel, "First Name:", ref y, labelWidth, controlWidth);
            txtLastName = CreateLabeledTextBox(formPanel, "Last Name:", ref y, labelWidth, controlWidth);
            txtEmail = CreateLabeledTextBox(formPanel, "Email:", ref y, labelWidth, controlWidth);
            txtPhone = CreateLabeledTextBox(formPanel, "Phone:", ref y, labelWidth, controlWidth);
            txtAddress = CreateLabeledTextBox(formPanel, "Address:", ref y, labelWidth, controlWidth);

            // Date of Birth
            AddLabel(formPanel, "Date of Birth:", ref y, labelWidth);
            dtpDOB = new DateTimePicker();
            dtpDOB.Location = new Point(labelWidth + 30, y);
            dtpDOB.Size = new Size(controlWidth, 25);
            dtpDOB.Value = DateTime.Now.AddYears(-18);
            formPanel.Controls.Add(dtpDOB);
            y += 35;

            // Department ComboBox
            AddLabel(formPanel, "Department:", ref y, labelWidth);
            cmbDepartment = new ComboBox();
            cmbDepartment.Location = new Point(labelWidth + 30, y);
            cmbDepartment.Size = new Size(controlWidth, 25);
            cmbDepartment.Items.AddRange(new string[] { "Computer Science", "Mathematics", "Physics", "Engineering", "Business", "Arts" });
            cmbDepartment.SelectedIndex = 0;
            formPanel.Controls.Add(cmbDepartment);
            y += 40;

            // Buttons
            btnAddStudent = CreateFormButton("➕ Add Student", labelWidth, y, Color.FromArgb(76, 175, 80));
            btnUpdateStudent = CreateFormButton("✏️ Update", labelWidth + 120, y, Color.FromArgb(33, 150, 243));
            btnDeleteStudent = CreateFormButton("🗑️ Delete", labelWidth + 240, y, Color.FromArgb(244, 67, 54));
            btnClearStudent = CreateFormButton("🗑️ Clear", labelWidth + 360, y, Color.FromArgb(255, 193, 7));

            btnAddStudent.Click += BtnAddStudent_Click;
            btnUpdateStudent.Click += BtnUpdateStudent_Click;
            btnDeleteStudent.Click += BtnDeleteStudent_Click;
            btnClearStudent.Click += BtnClearStudent_Click;

            formPanel.Controls.AddRange(new Control[] { formTitle, btnAddStudent, btnUpdateStudent, btnDeleteStudent, btnClearStudent });

            // Right Panel - Students Grid
            dgvStudents = new DataGridView();
            dgvStudents.Dock = DockStyle.Fill;
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.SelectionChanged += DgvStudents_SelectionChanged;
            dgvStudents.RowHeadersVisible = false;

            // Configure columns
            dgvStudents.Columns.Add("StudentId", "ID");
            dgvStudents.Columns.Add("FullName", "Name");
            dgvStudents.Columns.Add("Email", "Email");
            dgvStudents.Columns.Add("Phone", "Phone");
            dgvStudents.Columns.Add("Department", "Department");

            splitContainer.Panel1.Controls.Add(formPanel);
            splitContainer.Panel2.Controls.Add(dgvStudents);
            studentsTab.Controls.Add(splitContainer);
        }

        private void BuildCoursesTab()
        {
            TabPage coursesTab = tabControl.TabPages[2];

            SplitContainer splitContainer = new SplitContainer();
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Orientation = Orientation.Vertical;
            splitContainer.SplitterDistance = 350;

            Panel formPanel = new Panel();
            formPanel.Dock = DockStyle.Fill;
            formPanel.Padding = new Padding(20);
            formPanel.BackColor = Color.FromArgb(40, 40, 50);

            Label formTitle = new Label();
            formTitle.Text = "📖 Course Information";
            formTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            formTitle.ForeColor = Color.White;
            formTitle.Location = new Point(20, 20);
            formTitle.AutoSize = true;

            int y = 60;
            int labelWidth = 120;
            int controlWidth = 250;

            txtCourseCode = CreateLabeledTextBox(formPanel, "Course Code:", ref y, labelWidth, controlWidth);
            txtCourseTitle = CreateLabeledTextBox(formPanel, "Title:", ref y, labelWidth, controlWidth);
            txtDescription = CreateLabeledTextBox(formPanel, "Description:", ref y, labelWidth, controlWidth);
            txtInstructor = CreateLabeledTextBox(formPanel, "Instructor:", ref y, labelWidth, controlWidth);
            txtSchedule = CreateLabeledTextBox(formPanel, "Schedule:", ref y, labelWidth, controlWidth);

            // Credits
            AddLabel(formPanel, "Credits:", ref y, labelWidth);
            nudCredits = new NumericUpDown();
            nudCredits.Location = new Point(labelWidth + 30, y);
            nudCredits.Size = new Size(controlWidth, 25);
            nudCredits.Minimum = 1;
            nudCredits.Maximum = 6;
            nudCredits.Value = 3;
            formPanel.Controls.Add(nudCredits);
            y += 35;

            // Department
            AddLabel(formPanel, "Department:", ref y, labelWidth);
            cmbCourseDepartment = new ComboBox();
            cmbCourseDepartment.Location = new Point(labelWidth + 30, y);
            cmbCourseDepartment.Size = new Size(controlWidth, 25);
            cmbCourseDepartment.Items.AddRange(new string[] { "Computer Science", "Mathematics", "Physics", "Engineering", "Business", "Arts" });
            cmbCourseDepartment.SelectedIndex = 0;
            formPanel.Controls.Add(cmbCourseDepartment);
            y += 40;

            // Buttons
            btnAddCourse = CreateFormButton("➕ Add Course", labelWidth, y, Color.FromArgb(76, 175, 80));
            btnUpdateCourse = CreateFormButton("✏️ Update", labelWidth + 120, y, Color.FromArgb(33, 150, 243));
            btnDeleteCourse = CreateFormButton("🗑️ Delete", labelWidth + 240, y, Color.FromArgb(244, 67, 54));
            btnClearCourse = CreateFormButton("🗑️ Clear", labelWidth + 360, y, Color.FromArgb(255, 193, 7));

            btnAddCourse.Click += BtnAddCourse_Click;
            btnUpdateCourse.Click += BtnUpdateCourse_Click;
            btnDeleteCourse.Click += BtnDeleteCourse_Click;
            btnClearCourse.Click += BtnClearCourse_Click;

            formPanel.Controls.AddRange(new Control[] { formTitle, btnAddCourse, btnUpdateCourse, btnDeleteCourse, btnClearCourse });

            // Courses Grid
            dgvCourses = new DataGridView();
            dgvCourses.Dock = DockStyle.Fill;
            dgvCourses.AllowUserToAddRows = false;
            dgvCourses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCourses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCourses.SelectionChanged += DgvCourses_SelectionChanged;
            dgvCourses.RowHeadersVisible = false;

            dgvCourses.Columns.Add("CourseCode", "Code");
            dgvCourses.Columns.Add("Title", "Title");
            dgvCourses.Columns.Add("Credits", "Credits");
            dgvCourses.Columns.Add("Department", "Department");
            dgvCourses.Columns.Add("Instructor", "Instructor");

            splitContainer.Panel1.Controls.Add(formPanel);
            splitContainer.Panel2.Controls.Add(dgvCourses);
            coursesTab.Controls.Add(splitContainer);
        }

        private void BuildEnrollmentsTab()
        {
            TabPage enrollmentsTab = tabControl.TabPages[3];
            enrollmentsTab.BackColor = Color.FromArgb(30, 30, 40);

            // Split Container for Enrollment Form and Grid
            SplitContainer splitContainer = new SplitContainer();
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Orientation = Orientation.Vertical;
            splitContainer.SplitterDistance = 200; // Smaller form area, more space for grid

            // Top Panel - Enrollment Form
            Panel enrollPanel = new Panel();
            enrollPanel.Dock = DockStyle.Fill;
            enrollPanel.Padding = new Padding(25);
            enrollPanel.BackColor = Color.FromArgb(40, 40, 50);

            // Title
            Label enrollTitle = new Label();
            enrollTitle.Text = "📝 Student Enrollment";
            enrollTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            enrollTitle.ForeColor = Color.White;
            enrollTitle.Location = new Point(20, 20);
            enrollTitle.AutoSize = true;

            // Student Selection Section
            Label lblStudent = new Label();
            lblStudent.Text = "👨‍🎓 Select Student:";
            lblStudent.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblStudent.ForeColor = Color.LightGray;
            lblStudent.Location = new Point(20, 70);
            lblStudent.AutoSize = true;

            cmbEnrollStudent = new ComboBox();
            cmbEnrollStudent.Location = new Point(180, 65);
            cmbEnrollStudent.Size = new Size(300, 30);
            cmbEnrollStudent.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEnrollStudent.Font = new Font("Segoe UI", 10);
            cmbEnrollStudent.BackColor = Color.FromArgb(60, 60, 70);
            cmbEnrollStudent.ForeColor = Color.White;

            // Course Selection Section
            Label lblCourse = new Label();
            lblCourse.Text = "📖 Select Course:";
            lblCourse.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblCourse.ForeColor = Color.LightGray;
            lblCourse.Location = new Point(20, 120);
            lblCourse.AutoSize = true;

            cmbEnrollCourse = new ComboBox();
            cmbEnrollCourse.Location = new Point(180, 115);
            cmbEnrollCourse.Size = new Size(300, 30);
            cmbEnrollCourse.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEnrollCourse.Font = new Font("Segoe UI", 10);
            cmbEnrollCourse.BackColor = Color.FromArgb(60, 60, 70);
            cmbEnrollCourse.ForeColor = Color.White;

            // Action Buttons - Horizontal Layout
            int buttonX = 500;
            int buttonY = 70;
            int buttonWidth = 160;

            btnEnroll = new Button();
            btnEnroll.Text = "✅ Enroll Student";
            btnEnroll.Location = new Point(buttonX, buttonY);
            btnEnroll.Size = new Size(buttonWidth, 35);
            btnEnroll.BackColor = Color.FromArgb(76, 175, 80);
            btnEnroll.ForeColor = Color.White;
            btnEnroll.FlatStyle = FlatStyle.Flat;
            btnEnroll.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnEnroll.Cursor = Cursors.Hand;
            btnEnroll.Click += BtnEnroll_Click;

            btnAssignGrade = new Button();
            btnAssignGrade.Text = "⭐ Assign Grade";
            btnAssignGrade.Location = new Point(buttonX + buttonWidth + 10, buttonY);
            btnAssignGrade.Size = new Size(buttonWidth, 35);
            btnAssignGrade.BackColor = Color.FromArgb(255, 193, 7);
            btnAssignGrade.ForeColor = Color.White;
            btnAssignGrade.FlatStyle = FlatStyle.Flat;
            btnAssignGrade.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnAssignGrade.Cursor = Cursors.Hand;
            btnAssignGrade.Click += BtnAssignGrade_Click;

            btnRemoveEnrollment = new Button();
            btnRemoveEnrollment.Text = "🗑️ Remove";
            btnRemoveEnrollment.Location = new Point(buttonX + (buttonWidth * 2) + 20, buttonY);
            btnRemoveEnrollment.Size = new Size(buttonWidth, 35);
            btnRemoveEnrollment.BackColor = Color.FromArgb(244, 67, 54);
            btnRemoveEnrollment.ForeColor = Color.White;
            btnRemoveEnrollment.FlatStyle = FlatStyle.Flat;
            btnRemoveEnrollment.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnRemoveEnrollment.Cursor = Cursors.Hand;
            btnRemoveEnrollment.Click += BtnRemoveEnrollment_Click;

            // Info Label
            Label lblInfo = new Label();
            lblInfo.Text = "Select a student and course, then click 'Enroll Student'";
            lblInfo.Font = new Font("Segoe UI", 10, FontStyle.Italic);
            lblInfo.ForeColor = Color.FromArgb(180, 180, 180);
            lblInfo.Location = new Point(20, 160);
            lblInfo.AutoSize = true;

            enrollPanel.Controls.AddRange(new Control[] {
                enrollTitle,
                lblStudent, cmbEnrollStudent,
                lblCourse, cmbEnrollCourse,
                btnEnroll, btnAssignGrade, btnRemoveEnrollment,
                lblInfo
            });

            // Bottom Panel - Enrollments Grid
            Panel gridPanel = new Panel();
            gridPanel.Dock = DockStyle.Fill;
            gridPanel.Padding = new Padding(10);
            gridPanel.BackColor = Color.FromArgb(30, 30, 40);

            // Grid Title
            Label gridTitle = new Label();
            gridTitle.Text = "📋 Current Enrollments";
            gridTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            gridTitle.ForeColor = Color.White;
            gridTitle.Dock = DockStyle.Top;
            gridTitle.Height = 40;
            gridTitle.TextAlign = ContentAlignment.MiddleLeft;
            gridTitle.Padding = new Padding(10, 0, 0, 0);

            // Enrollments Grid
            dgvEnrollments = new DataGridView();
            dgvEnrollments.Dock = DockStyle.Fill;
            dgvEnrollments.AllowUserToAddRows = false;
            dgvEnrollments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEnrollments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEnrollments.RowHeadersVisible = false;
            dgvEnrollments.ReadOnly = true;

            // Configure columns - NO DATE COLUMN
            dgvEnrollments.Columns.Add("StudentName", "Student");
            dgvEnrollments.Columns.Add("CourseTitle", "Course");
            dgvEnrollments.Columns.Add("Grade", "Grade");

            // Style the grid
            dgvEnrollments.BackgroundColor = Color.FromArgb(40, 40, 50);
            dgvEnrollments.GridColor = Color.FromArgb(80, 80, 90);
            dgvEnrollments.DefaultCellStyle.BackColor = Color.FromArgb(50, 50, 60);
            dgvEnrollments.DefaultCellStyle.ForeColor = Color.White;
            dgvEnrollments.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 122, 204);
            dgvEnrollments.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvEnrollments.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(60, 60, 70);
            dgvEnrollments.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvEnrollments.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvEnrollments.EnableHeadersVisualStyles = false;

            gridPanel.Controls.Add(gridTitle);
            gridPanel.Controls.Add(dgvEnrollments);

            splitContainer.Panel1.Controls.Add(enrollPanel);
            splitContainer.Panel2.Controls.Add(gridPanel);
            enrollmentsTab.Controls.Add(splitContainer);
        }

        #region Helper Methods
        private TextBox CreateLabeledTextBox(Panel panel, string labelText, ref int yPos, int labelWidth, int controlWidth)
        {
            AddLabel(panel, labelText, ref yPos, labelWidth);

            TextBox textBox = new TextBox();
            textBox.Location = new Point(labelWidth + 30, yPos - 25);
            textBox.Size = new Size(controlWidth, 25);
            textBox.BackColor = Color.FromArgb(60, 60, 70);
            textBox.ForeColor = Color.White;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            panel.Controls.Add(textBox);

            return textBox;
        }

        private void AddLabel(Panel panel, string text, ref int yPos, int labelWidth)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(20, yPos);
            label.Size = new Size(labelWidth, 25);
            label.TextAlign = ContentAlignment.MiddleRight;
            label.ForeColor = Color.LightGray;
            panel.Controls.Add(label);
            yPos += 35;
        }

        private Button CreateFormButton(string text, int x, int y, Color color)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(150, 35),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private void ApplyModernTheme()
        {
            Action<Control> applyTheme = null;
            applyTheme = (Control ctrl) =>
            {
                if (ctrl is Button btn)
                {
                    btn.FlatAppearance.BorderSize = 0;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(
                        Math.Min(btn.BackColor.R + 20, 255),
                        Math.Min(btn.BackColor.G + 20, 255),
                        Math.Min(btn.BackColor.B + 20, 255));
                    btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(
                        Math.Max(btn.BackColor.R - 20, 0),
                        Math.Max(btn.BackColor.G - 20, 0),
                        Math.Max(btn.BackColor.B - 20, 0));
                }
                else if (ctrl is DataGridView dgv)
                {
                    dgv.BackgroundColor = Color.FromArgb(40, 40, 50);
                    dgv.GridColor = Color.FromArgb(80, 80, 90);
                    dgv.DefaultCellStyle.BackColor = Color.FromArgb(50, 50, 60);
                    dgv.DefaultCellStyle.ForeColor = Color.White;
                    dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 122, 204);
                    dgv.DefaultCellStyle.SelectionForeColor = Color.White;
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(60, 60, 70);
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    dgv.EnableHeadersVisualStyles = false;
                    dgv.BorderStyle = BorderStyle.None;
                }
                else if (ctrl is ComboBox cmb)
                {
                    cmb.BackColor = Color.FromArgb(60, 60, 70);
                    cmb.ForeColor = Color.White;
                    cmb.FlatStyle = FlatStyle.Flat;
                }
                else if (ctrl is TextBox txt)
                {
                    txt.BackColor = Color.FromArgb(60, 60, 70);
                    txt.ForeColor = Color.White;
                }
                else if (ctrl is DateTimePicker dtp)
                {
                    dtp.CalendarMonthBackground = Color.FromArgb(60, 60, 70);
                    dtp.CalendarTitleBackColor = Color.FromArgb(80, 80, 90);
                    dtp.CalendarForeColor = Color.White;
                }

                foreach (Control child in ctrl.Controls)
                {
                    applyTheme(child);
                }
            };

            applyTheme(this);
        }
        #endregion

        #region Data Management
        private void LoadData()
        {
            try
            {
                // Load students
                if (File.Exists(StudentsFile))
                {
                    string json = File.ReadAllText(StudentsFile);
                    students = JsonSerializer.Deserialize<List<Student>>(json) ?? new List<Student>();
                }

                // Load courses
                if (File.Exists(CoursesFile))
                {
                    string json = File.ReadAllText(CoursesFile);
                    courses = JsonSerializer.Deserialize<List<Course>>(json) ?? new List<Course>();
                }

                // Load enrollments
                if (File.Exists(EnrollmentsFile))
                {
                    string json = File.ReadAllText(EnrollmentsFile);
                    enrollments = JsonSerializer.Deserialize<List<Enrollment>>(json) ?? new List<Enrollment>();
                }

                // Add sample data if empty
                if (students.Count == 0)
                {
                    students.Add(new Student
                    {
                        StudentId = "1",
                        FirstName = "Marwan",
                        LastName = "Ahmed",
                        Email = "marwan@email.com",
                        Phone = "01117287539",
                        Department = "Computer Science"
                    });
                }

                if (courses.Count == 0)
                {
                    courses.Add(new Course
                    {
                        CourseCode = "CS101",
                        Title = "Introduction to Programming",
                        Credits = 3,
                        Department = "Computer Science",
                        Instructor = "Dr. Amal"
                    });
                }

                RefreshGrids();
                RefreshComboBoxes();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveData()
        {
            try
            {
                File.WriteAllText(StudentsFile, JsonSerializer.Serialize(students, new JsonSerializerOptions { WriteIndented = true }));
                File.WriteAllText(CoursesFile, JsonSerializer.Serialize(courses, new JsonSerializerOptions { WriteIndented = true }));
                File.WriteAllText(EnrollmentsFile, JsonSerializer.Serialize(enrollments, new JsonSerializerOptions { WriteIndented = true }));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshGrids()
        {
            // Refresh Students Grid
            dgvStudents.Rows.Clear();
            foreach (var student in students)
            {
                dgvStudents.Rows.Add(student.StudentId, student.FullName, student.Email, student.Phone, student.Department);
            }

            // Refresh Courses Grid
            dgvCourses.Rows.Clear();
            foreach (var course in courses)
            {
                dgvCourses.Rows.Add(course.CourseCode, course.Title, course.Credits, course.Department, course.Instructor);
            }

            // Refresh Enrollments Grid - NO DATE COLUMN
            dgvEnrollments.Rows.Clear();
            foreach (var enrollment in enrollments)
            {
                dgvEnrollments.Rows.Add(enrollment.StudentName, enrollment.CourseTitle, enrollment.Grade);
            }
        }

        private void RefreshComboBoxes()
        {
            cmbEnrollStudent.Items.Clear();
            foreach (var student in students)
            {
                cmbEnrollStudent.Items.Add($"{student.StudentId} - {student.FullName}");
            }
            if (cmbEnrollStudent.Items.Count > 0) cmbEnrollStudent.SelectedIndex = 0;

            cmbEnrollCourse.Items.Clear();
            foreach (var course in courses)
            {
                cmbEnrollCourse.Items.Add($"{course.CourseCode} - {course.Title}");
            }
            if (cmbEnrollCourse.Items.Count > 0) cmbEnrollCourse.SelectedIndex = 0;
        }
        #endregion

        #region Event Handlers
        private void TabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDashboard();
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.ToLower();

            if (tabControl.SelectedIndex == 1) // Students tab
            {
                dgvStudents.Rows.Clear();
                foreach (var student in students.Where(s =>
                    s.FullName.ToLower().Contains(searchText) ||
                    s.StudentId.ToLower().Contains(searchText) ||
                    s.Email.ToLower().Contains(searchText) ||
                    s.Department.ToLower().Contains(searchText)))
                {
                    dgvStudents.Rows.Add(student.StudentId, student.FullName, student.Email, student.Phone, student.Department);
                }
            }
            else if (tabControl.SelectedIndex == 2) // Courses tab
            {
                dgvCourses.Rows.Clear();
                foreach (var course in courses.Where(c =>
                    c.Title.ToLower().Contains(searchText) ||
                    c.CourseCode.ToLower().Contains(searchText) ||
                    c.Department.ToLower().Contains(searchText) ||
                    c.Instructor.ToLower().Contains(searchText)))
                {
                    dgvCourses.Rows.Add(course.CourseCode, course.Title, course.Credits, course.Department, course.Instructor);
                }
            }
            else if (tabControl.SelectedIndex == 3) // Enrollments tab
            {
                dgvEnrollments.Rows.Clear();
                foreach (var enrollment in enrollments.Where(env =>
                    env.StudentName.ToLower().Contains(searchText) ||
                    env.CourseTitle.ToLower().Contains(searchText) ||
                    env.Grade.ToLower().Contains(searchText)))
                {
                    dgvEnrollments.Rows.Add(enrollment.StudentName, enrollment.CourseTitle, enrollment.Grade);
                }
            }
        }

        private void UpdateDashboard()
        {
            // Update recent activity
            var recentActivities = new List<string>();

            // Get recent enrollments (last 5)
            var recentEnrollments = enrollments.Take(5);
            foreach (var enrollment in recentEnrollments)
            {
                recentActivities.Add($"• {enrollment.StudentName} enrolled in {enrollment.CourseTitle}");
            }

            // Add student activities
            var recentStudents = students.OrderByDescending(s => s.EnrollmentDate).Take(3);
            foreach (var student in recentStudents)
            {
                recentActivities.Add($"• {student.FullName} joined ({student.Department})");
            }

            if (lblRecentActivity != null)
            {
                lblRecentActivity.Text = recentActivities.Count > 0
                    ? string.Join("\n", recentActivities)
                    : "No recent activity";
            }

            // Update all stat cards
            foreach (TabPage tab in tabControl.TabPages)
            {
                if (tab.Text == "📊 Dashboard")
                {
                    foreach (Control ctrl in tab.Controls)
                    {
                        if (ctrl is Panel panel)
                        {
                            foreach (Control innerCtrl in panel.Controls)
                            {
                                if (innerCtrl is TableLayoutPanel table)
                                {
                                    foreach (Control card in table.Controls)
                                    {
                                        if (card is Panel cardPanel)
                                        {
                                            foreach (Control label in cardPanel.Controls)
                                            {
                                                if (label is Label lbl)
                                                {
                                                    if (lbl.Name == "lblTotalStudents") lbl.Text = students.Count.ToString();
                                                    else if (lbl.Name == "lblTotalCourses") lbl.Text = courses.Count.ToString();
                                                    else if (lbl.Name == "lblEnrollments") lbl.Text = enrollments.Count.ToString();
                                                }
                                            }
                                        }
                                    }
                                }
                                else if (innerCtrl is Label lbl && innerCtrl.Name == "lblRecentActivity")
                                {
                                    lbl.Text = recentActivities.Count > 0
                                        ? string.Join("\n", recentActivities)
                                        : "No recent activity";
                                }
                            }
                        }
                    }
                }
            }
        }

        private void DgvStudents_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count > 0)
            {
                var row = dgvStudents.SelectedRows[0];
                string studentId = row.Cells[0].Value.ToString();
                var student = students.FirstOrDefault(s => s.StudentId == studentId);

                if (student != null)
                {
                    txtStudentId.Text = student.StudentId;
                    txtFirstName.Text = student.FirstName;
                    txtLastName.Text = student.LastName;
                    txtEmail.Text = student.Email;
                    txtPhone.Text = student.Phone;
                    txtAddress.Text = student.Address;
                    dtpDOB.Value = student.DateOfBirth;
                    cmbDepartment.Text = student.Department;
                }
            }
        }

        private void DgvCourses_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCourses.SelectedRows.Count > 0)
            {
                var row = dgvCourses.SelectedRows[0];
                string courseCode = row.Cells[0].Value.ToString();
                var course = courses.FirstOrDefault(c => c.CourseCode == courseCode);

                if (course != null)
                {
                    txtCourseCode.Text = course.CourseCode;
                    txtCourseTitle.Text = course.Title;
                    txtDescription.Text = course.Description;
                    txtInstructor.Text = course.Instructor;
                    txtSchedule.Text = course.Schedule;
                    nudCredits.Value = course.Credits;
                    cmbCourseDepartment.Text = course.Department;
                }
            }
        }
        #endregion

        #region Button Click Events
        private void BtnAddStudent_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentId.Text) || string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Student ID and First Name are required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var student = new Student
            {
                StudentId = txtStudentId.Text,
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                Email = txtEmail.Text,
                Phone = txtPhone.Text,
                DateOfBirth = dtpDOB.Value,
                Address = txtAddress.Text,
                Department = cmbDepartment.Text,
                EnrollmentDate = DateTime.Now
            };

            students.Add(student);
            RefreshGrids();
            RefreshComboBoxes();
            SaveData();
            UpdateDashboard();

            MessageBox.Show("Student added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearStudentForm();
        }

        private void BtnUpdateStudent_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student to update!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var row = dgvStudents.SelectedRows[0];
            string studentId = row.Cells[0].Value.ToString();
            var student = students.FirstOrDefault(s => s.StudentId == studentId);

            if (student != null)
            {
                student.FirstName = txtFirstName.Text;
                student.LastName = txtLastName.Text;
                student.Email = txtEmail.Text;
                student.Phone = txtPhone.Text;
                student.DateOfBirth = dtpDOB.Value;
                student.Address = txtAddress.Text;
                student.Department = cmbDepartment.Text;

                RefreshGrids();
                SaveData();
                UpdateDashboard();

                MessageBox.Show("Student updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDeleteStudent_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student to delete!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this student?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                var row = dgvStudents.SelectedRows[0];
                string studentId = row.Cells[0].Value.ToString();
                students.RemoveAll(s => s.StudentId == studentId);

                RefreshGrids();
                RefreshComboBoxes();
                SaveData();
                UpdateDashboard();
                ClearStudentForm();

                MessageBox.Show("Student deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnClearStudent_Click(object sender, EventArgs e)
        {
            ClearStudentForm();
        }

        private void ClearStudentForm()
        {
            txtStudentId.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            dtpDOB.Value = DateTime.Now.AddYears(-18);
            cmbDepartment.SelectedIndex = 0;
        }

        private void BtnAddCourse_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCourseCode.Text) || string.IsNullOrWhiteSpace(txtCourseTitle.Text))
            {
                MessageBox.Show("Course Code and Title are required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var course = new Course
            {
                CourseCode = txtCourseCode.Text,
                Title = txtCourseTitle.Text,
                Description = txtDescription.Text,
                Credits = (int)nudCredits.Value,
                Department = cmbCourseDepartment.Text,
                Instructor = txtInstructor.Text,
                Schedule = txtSchedule.Text
            };

            courses.Add(course);
            RefreshGrids();
            RefreshComboBoxes();
            SaveData();
            UpdateDashboard();

            MessageBox.Show("Course added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearCourseForm();
        }

        private void BtnUpdateCourse_Click(object sender, EventArgs e)
        {
            if (dgvCourses.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a course to update!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var row = dgvCourses.SelectedRows[0];
            string courseCode = row.Cells[0].Value.ToString();
            var course = courses.FirstOrDefault(c => c.CourseCode == courseCode);

            if (course != null)
            {
                course.Title = txtCourseTitle.Text;
                course.Description = txtDescription.Text;
                course.Credits = (int)nudCredits.Value;
                course.Department = cmbCourseDepartment.Text;
                course.Instructor = txtInstructor.Text;
                course.Schedule = txtSchedule.Text;

                RefreshGrids();
                SaveData();
                UpdateDashboard();

                MessageBox.Show("Course updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDeleteCourse_Click(object sender, EventArgs e)
        {
            if (dgvCourses.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a course to delete!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this course?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                var row = dgvCourses.SelectedRows[0];
                string courseCode = row.Cells[0].Value.ToString();
                courses.RemoveAll(c => c.CourseCode == courseCode);

                RefreshGrids();
                RefreshComboBoxes();
                SaveData();
                UpdateDashboard();
                ClearCourseForm();

                MessageBox.Show("Course deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnClearCourse_Click(object sender, EventArgs e)
        {
            ClearCourseForm();
        }

        private void ClearCourseForm()
        {
            txtCourseCode.Clear();
            txtCourseTitle.Clear();
            txtDescription.Clear();
            txtInstructor.Clear();
            txtSchedule.Clear();
            nudCredits.Value = 3;
            cmbCourseDepartment.SelectedIndex = 0;
        }

        private void BtnEnroll_Click(object sender, EventArgs e)
        {
            if (cmbEnrollStudent.SelectedItem == null || cmbEnrollCourse.SelectedItem == null)
            {
                MessageBox.Show("Please select both a student and a course!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string studentInfo = cmbEnrollStudent.SelectedItem.ToString();
            string courseInfo = cmbEnrollCourse.SelectedItem.ToString();

            string studentId = studentInfo.Split('-')[0].Trim();
            string courseCode = courseInfo.Split('-')[0].Trim();

            var student = students.FirstOrDefault(s => s.StudentId == studentId);
            var course = courses.FirstOrDefault(c => c.CourseCode == courseCode);

            if (student == null || course == null)
            {
                MessageBox.Show("Invalid selection!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Check if already enrolled
            if (enrollments.Any(e => e.StudentId == studentId && e.CourseCode == courseCode))
            {
                MessageBox.Show("This student is already enrolled in this course!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var enrollment = new Enrollment
            {
                StudentId = studentId,
                StudentName = student.FullName,
                CourseCode = courseCode,
                CourseTitle = course.Title,
                Grade = "Pending" // Default grade
            };

            enrollments.Add(enrollment);
            RefreshGrids();
            SaveData();
            UpdateDashboard();

            MessageBox.Show("Student enrolled successfully!\nDefault grade: Pending", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnAssignGrade_Click(object sender, EventArgs e)
        {
            if (dgvEnrollments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an enrollment to assign grade!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (var gradeForm = new GradeForm())
            {
                if (gradeForm.ShowDialog() == DialogResult.OK)
                {
                    var row = dgvEnrollments.SelectedRows[0];
                    string studentName = row.Cells[0].Value.ToString();
                    string courseTitle = row.Cells[1].Value.ToString();

                    var enrollment = enrollments.FirstOrDefault(env =>
                        env.StudentName == studentName && env.CourseTitle == courseTitle);

                    if (enrollment != null)
                    {
                        enrollment.Grade = gradeForm.Grade;
                        RefreshGrids();
                        SaveData();

                        MessageBox.Show($"Grade '{gradeForm.Grade}' assigned successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void BtnRemoveEnrollment_Click(object sender, EventArgs e)
        {
            if (dgvEnrollments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an enrollment to remove!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Are you sure you want to remove this enrollment?", "Confirm Remove",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                var row = dgvEnrollments.SelectedRows[0];
                string studentName = row.Cells[0].Value.ToString();
                string courseTitle = row.Cells[1].Value.ToString();

                enrollments.RemoveAll(env =>
                    env.StudentName == studentName && env.CourseTitle == courseTitle);

                RefreshGrids();
                SaveData();
                UpdateDashboard();

                MessageBox.Show("Enrollment removed successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnExportData_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV Files|*.csv|JSON Files|*.json|Text Files|*.txt";
                sfd.FileName = $"StudentManagement_Export_{DateTime.Now:yyyyMMdd_HHmm}";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        StringBuilder csv = new StringBuilder();
                        csv.AppendLine("Type,ID,Name,Details");

                        foreach (var student in students)
                        {
                            csv.AppendLine($"Student,{student.StudentId},{student.FullName},{student.Department}");
                        }

                        foreach (var course in courses)
                        {
                            csv.AppendLine($"Course,{course.CourseCode},{course.Title},{course.Instructor}");
                        }

                        foreach (var enrollment in enrollments)
                        {
                            csv.AppendLine($"Enrollment,{enrollment.StudentId},{enrollment.StudentName},{enrollment.CourseTitle},{enrollment.Grade}");
                        }

                        File.WriteAllText(sfd.FileName, csv.ToString());

                        MessageBox.Show($"Data exported successfully to:\n{sfd.FileName}", "Export Complete",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error exporting data: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnImportData_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "JSON Files|*.json|All Files|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string json = File.ReadAllText(ofd.FileName);

                        // Try to detect what type of data it is
                        if (json.Contains("\"StudentId\""))
                        {
                            var importedStudents = JsonSerializer.Deserialize<List<Student>>(json);
                            if (importedStudents != null)
                            {
                                students.AddRange(importedStudents);
                                RefreshGrids();
                                RefreshComboBoxes();
                                SaveData();
                                UpdateDashboard();

                                MessageBox.Show($"{importedStudents.Count} students imported successfully!",
                                    "Import Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Unsupported file format!", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error importing data: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        #endregion
    }
    #endregion
}