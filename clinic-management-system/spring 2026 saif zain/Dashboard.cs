using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SQLite;

namespace spring_2026_saif_zain
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();

            // ربط حدث تحميل الفورم
            this.Load += new EventHandler(Dashboard_Load);
        }

        // =====================================================
        // تحميل الفورم
        // =====================================================
        private void Dashboard_Load(object sender, EventArgs e)
        {
            CreateTables();
            LoadDashboardData();
        }

        // =====================================================
        // إنشاء الجداول
        // =====================================================
        private void CreateTables()
        {
            try
            {
                using (SQLiteConnection conn =
                    new SQLiteConnection("Data Source=Clinic.db;Version=3;"))
                {
                    conn.Open();

                    string sql = @"

                    CREATE TABLE IF NOT EXISTS Patients (
                        PatientID INTEGER PRIMARY KEY AUTOINCREMENT,
                        FullName TEXT NOT NULL,
                        Phone TEXT,
                        DateOfBirth TEXT,
                        Gender TEXT,
                        Address TEXT,
                        RegistrationDate DATETIME DEFAULT CURRENT_TIMESTAMP,
                        BloodType TEXT,
                        HasDiabetes INTEGER,
                        HasHypertension INTEGER,
                        HasHeartDisease INTEGER,
                        HasAllergy INTEGER
                    );

                    CREATE TABLE IF NOT EXISTS Appointments (
                        AppointmentID INTEGER PRIMARY KEY AUTOINCREMENT,
                        PatientID INTEGER,
                        AppointmentDate DATETIME,
                        Reason TEXT,
                        Status TEXT DEFAULT 'Scheduled',
                        PatientName TEXT,
                        DoctorName TEXT,
                        Time TEXT,
                        Notes TEXT
                    );

                    CREATE TABLE IF NOT EXISTS Doctors (
                        DoctorID INTEGER PRIMARY KEY AUTOINCREMENT,
                        DoctorName TEXT NOT NULL,
                        Specialization TEXT,
                        Phone TEXT,
                        Fee DECIMAL(10,2),
                        WorkingDays TEXT,
                        CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP
                    );

                    CREATE TABLE IF NOT EXISTS Invoices (
                        InvoiceID INTEGER PRIMARY KEY AUTOINCREMENT,
                        InvoiceDate DATETIME,
                        PatientName TEXT,
                        DoctorName TEXT,
                        ConsultFee REAL,
                        LabTests REAL,
                        Medications REAL,
                        DiscountPercent REAL,
                        Subtotal REAL,
                        DiscountAmount REAL,
                        TotalDue REAL
                    );
                    ";

                    using (SQLiteCommand cmd =
                        new SQLiteCommand(sql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطأ في إنشاء الجداول: " + ex.Message);
            }
        }

        // =====================================================
        // تحميل بيانات الداشبورد
        // =====================================================
        private void LoadDashboardData()
        {
            try
            {
                using (SQLiteConnection conn =
                    new SQLiteConnection("Data Source=Clinic.db;Version=3;"))
                {
                    conn.Open();

                    // =========================
                    // عدد المرضى
                    // =========================
                    string query1 =
                        "SELECT COUNT(*) FROM Patients";

                    using (SQLiteCommand cmd =
                        new SQLiteCommand(query1, conn))
                    {
                        int totalPatients =
                            Convert.ToInt32(cmd.ExecuteScalar());

                        lbln1.Text =
                            totalPatients.ToString();
                    }

                    // =========================
                    // مواعيد اليوم
                    // =========================
                    string query2 = @"
                    SELECT COUNT(*)
                    FROM Appointments
                    WHERE date(AppointmentDate)
                    = date('now','localtime')
                    ";

                    using (SQLiteCommand cmd =
                        new SQLiteCommand(query2, conn))
                    {
                        int todayAppointments =
                            Convert.ToInt32(cmd.ExecuteScalar());

                        labeltoday.Text =
                            todayAppointments.ToString();
                    }

                    // =========================
                    // الإيرادات
                    // =========================
                    string query3 = @"
                    SELECT IFNULL(SUM(TotalDue),0)
                    FROM Invoices
                    ";

                    using (SQLiteCommand cmd =
                        new SQLiteCommand(query3, conn))
                    {
                        decimal revenue =
                            Convert.ToDecimal(cmd.ExecuteScalar());

                        label4.Text =
                            revenue.ToString("N0") + " JD";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطأ في تحميل البيانات: " + ex.Message);
            }
        }

        // =====================================================
        // Add Patient
        // =====================================================
        private void Addpatient_Click(object sender, EventArgs e)
        {
            AADDpatient frm = new AADDpatient();

            frm.WindowState = FormWindowState.Maximized;
            frm.Show();

            this.Hide();
        }

        // =====================================================
        // Book Appointment
        // =====================================================
        private void newapt_Click(object sender, EventArgs e)
        {
            Book_Appointment frm =
                new Book_Appointment();

            frm.WindowState =
                FormWindowState.Maximized;

            frm.Show();

            this.Hide();
        }

        // =====================================================
        // View Patients
        // =====================================================
        private void patients_Click(object sender, EventArgs e)
        {
            ViewPatients frm = new ViewPatients();

            frm.WindowState =
                FormWindowState.Maximized;

            frm.Show();

            this.Hide();
        }

        // =====================================================
        // Doctors
        // =====================================================
        private void doctors_Click(object sender, EventArgs e)
        {
            Doctors_Management frm =
                new Doctors_Management();

            frm.WindowState =
                FormWindowState.Maximized;

            frm.Show();

            this.Hide();
        }

        // =====================================================
        // Billing
        // =====================================================
        private void billing_Click(object sender, EventArgs e)
        {
            Billing frm = new Billing();

            frm.WindowState =
                FormWindowState.Maximized;

            frm.Show();

            this.Hide();
        }

        // =====================================================
        // Reports
        // =====================================================
        private void reports_Click(object sender, EventArgs e)
        {
            Reports frm = new Reports();

            frm.WindowState =
                FormWindowState.Maximized;

            frm.Show();

            this.Hide();
        }

        // =====================================================
        // Logout
        // =====================================================
        private void logout_Click(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                "هل أنت متأكد من تسجيل الخروج؟",
                "تأكيد",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // =====================================================
        // Events فارغة
        // =====================================================
        private void button2_Click(object sender, EventArgs e) { }

        private void lblt1_Click(object sender, EventArgs e) { }

        private void panel3_Paint(object sender, PaintEventArgs e) { }

        private void label3_Click(object sender, EventArgs e) { }

        private void panel2_Paint(object sender, PaintEventArgs e) { lblDate.Text = DateTime.Now.ToString("dd/MM/yyyy"); }

        // =====================================================
        // زر إضافي
        // =====================================================
        private void button1_Click(object sender, EventArgs e)
        {
            AADDpatient addPatient =
                new AADDpatient();

            addPatient.WindowState =
                FormWindowState.Maximized;

            addPatient.Show();

            this.Hide();
        }
        private void appointmenits_Click(object sender, EventArgs e)
        {
            Book_Appointment frm = new Book_Appointment();
            frm.Show();
            this.Hide();
        }

        private void btnreports_Click(object sender, EventArgs e)
        {
            Reports frm = new Reports();
            frm.Show();
            this.Hide();
        }

        private void Dashboard_Load_1(object sender, EventArgs e)
        {
            Dashboard_Load(sender, e);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }

}
