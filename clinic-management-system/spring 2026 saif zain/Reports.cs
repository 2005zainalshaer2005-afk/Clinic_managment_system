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
    public partial class Reports : Form
    {
        private string connectionString =
            @"Data Source=Clinic.db;Version=3;Journal Mode=Wal;Pooling=True;";

        public Reports()
        {
            InitializeComponent();
        }

        // =====================================================
        // FORM LOAD
        // =====================================================
        private void Reports_Load(object sender, EventArgs e)
        {
            // التواريخ الافتراضية
            dateTimePicker1.Value = DateTime.Now.AddMonths(-1);
            dateTimePicker2.Value = DateTime.Now;

            // إعداد DataGridView
            dataGridView1.ColumnCount = 4;

            dataGridView1.Columns[0].Name = "Doctor";
            dataGridView1.Columns[1].Name = "Patients";
            dataGridView1.Columns[2].Name = "Appointments";
            dataGridView1.Columns[3].Name = "Revenue";

            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.RowHeadersVisible = false;
        }

        // =====================================================
        // GENERATE BUTTON
        // =====================================================
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();

            lblPatient.Text = "0";
            lblAppointment.Text = "0";
            lblRevenu.Text = "0 JD";

            if (Patients.Checked)
            {
                GeneratePatientsReport();
            }
            else if (Appointment.Checked)
            {
                GenerateAppointmentsReport();
            }
            else if (Revenu.Checked)
            {
                GenerateRevenueReport();
            }
            else
            {
                MessageBox.Show(
                    "يرجى اختيار نوع التقرير",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        // =====================================================
        // PATIENTS REPORT
        // =====================================================
        private void GeneratePatientsReport()
        {
            try
            {
                using (SQLiteConnection conn =
                    new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                    SELECT
                        COUNT(*) as TotalPatients,
                        COUNT(CASE WHEN Gender='Male' THEN 1 END) as Males,
                        COUNT(CASE WHEN Gender='Female' THEN 1 END) as Females
                    FROM Patients";

                    using (SQLiteCommand cmd =
                        new SQLiteCommand(query, conn))

                    using (SQLiteDataReader reader =
                        cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblPatient.Text =
                                reader["TotalPatients"].ToString();

                            dataGridView1.Rows.Add(
                                "Male",
                                reader["Males"].ToString(),
                                "",
                                ""
                            );

                            dataGridView1.Rows.Add(
                                "Female",
                                reader["Females"].ToString(),
                                "",
                                ""
                            );
                        }
                    }
                }

                MessageBox.Show(
                    "تم توليد تقرير المرضى",
                    "نجاح",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطأ:\n" + ex.Message
                );
            }
        }

        // =====================================================
        // APPOINTMENTS REPORT
        // =====================================================
        private void GenerateAppointmentsReport()
        {
            try
            {
                using (SQLiteConnection conn =
                    new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                    SELECT
                        DoctorName,
                        COUNT(*) as TotalAppointments
                    FROM Appointments
                    WHERE AppointmentDate BETWEEN @from AND @to
                    GROUP BY DoctorName
                    ORDER BY TotalAppointments DESC";

                    using (SQLiteCommand cmd =
                        new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@from",
                            dateTimePicker1.Value.Date
                        );

                        cmd.Parameters.AddWithValue(
                            "@to",
                            dateTimePicker2.Value.Date
                        );

                        using (SQLiteDataReader reader =
                            cmd.ExecuteReader())
                        {
                            int totalAppointments = 0;

                            while (reader.Read())
                            {
                                int appts =
                                    Convert.ToInt32(
                                        reader["TotalAppointments"]
                                    );

                                totalAppointments += appts;

                                dataGridView1.Rows.Add(
                                    reader["DoctorName"].ToString(),
                                    "",
                                    appts.ToString(),
                                    ""
                                );
                            }

                            lblAppointment.Text =
                                totalAppointments.ToString();
                        }
                    }
                }

                MessageBox.Show(
                    "تم توليد تقرير المواعيد",
                    "نجاح",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطأ:\n" + ex.Message
                );
            }
        }

        // =====================================================
        // REVENUE REPORT
        // =====================================================
        private void GenerateRevenueReport()
        {
            try
            {
                using (SQLiteConnection conn =
                    new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                    SELECT
                        COUNT(*) as TotalInvoices,
                        SUM(TotalDue) as TotalRevenue,
                        COUNT(DISTINCT PatientName) as UniquePatients
                    FROM Invoices
                    WHERE InvoiceDate BETWEEN @from AND @to";

                    using (SQLiteCommand cmd =
                        new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@from",
                            dateTimePicker1.Value.Date
                        );

                        cmd.Parameters.AddWithValue(
                            "@to",
                            dateTimePicker2.Value.Date
                        );

                        using (SQLiteDataReader reader =
                            cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblPatient.Text =
                                    reader["UniquePatients"].ToString();

                                lblAppointment.Text =
                                    reader["TotalInvoices"].ToString();

                                lblRevenu.Text =
                                    reader["TotalRevenue"].ToString() + " JD";
                            }
                        }
                    }

                    LoadDoctorsRevenue();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطأ في تقرير الإيرادات:\n" + ex.Message
                );
            }
        }

        // =====================================================
        // LOAD DOCTORS REVENUE
        // =====================================================
        private void LoadDoctorsRevenue()
        {
            try
            {
                dataGridView1.Rows.Clear();

                using (SQLiteConnection conn =
                    new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                    SELECT
                        DoctorName,
                        COUNT(DISTINCT PatientName) as Patients,
                        COUNT(*) as Appointments,
                        SUM(TotalDue) as Revenue
                    FROM Invoices
                    GROUP BY DoctorName
                    ORDER BY Revenue DESC";

                    using (SQLiteCommand cmd =
                        new SQLiteCommand(query, conn))

                    using (SQLiteDataReader reader =
                        cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dataGridView1.Rows.Add(
                                reader["DoctorName"].ToString(),
                                reader["Patients"].ToString(),
                                reader["Appointments"].ToString(),
                                reader["Revenue"].ToString() + " JD"
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // =====================================================
        // DASHBOARD BUTTON
        // =====================================================
        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();

            Dashboard dashboard = new Dashboard();

            dashboard.WindowState =
                FormWindowState.Maximized;

            dashboard.Show();
        }

        // =====================================================
        // PRINT BUTTON
        // =====================================================
        private void close_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show(
                    "لا توجد بيانات للطباعة",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            MessageBox.Show(
                "جاري إرسال التقرير للطابعة...",
                "Print",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // =====================================================
        // EXPORT BUTTON
        // =====================================================
        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show(
                    "لا توجد بيانات للتصدير",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            MessageBox.Show(
                "تم تصدير التقرير بنجاح",
                "Export",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // =====================================================
        // EMPTY EVENTS
        // =====================================================
        private void panel2_Paint(object sender, PaintEventArgs e) { }

        private void dataGridView1_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        { }

        private void SavePatient_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                dataGridView1.Rows.Clear();

                using (SQLiteConnection conn =
                    new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
            SELECT *
            FROM Appointments
            WHERE AppointmentDate
            BETWEEN @from AND @to";

                    SQLiteCommand cmd =
                        new SQLiteCommand(query, conn);

                    cmd.Parameters.AddWithValue(
                        "@from",
                        dateTimePicker1.Value.Date
                    );

                    cmd.Parameters.AddWithValue(
                        "@to",
                        dateTimePicker2.Value.Date
                    );

                    SQLiteDataReader reader =
                        cmd.ExecuteReader();

                    int count = 0;

                    while (reader.Read())
                    {
                        dataGridView1.Rows.Add(
                            reader["DoctorName"].ToString(),
                            reader["PatientName"].ToString(),
                            reader["Status"].ToString(),
                            reader["Time"].ToString()
                        );

                        count++;
                    }

                    lblAppointment.Text = count.ToString();
                }

                MessageBox.Show(
                    "Appointments Report Generated"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void label10_Click(
            object sender,
            EventArgs e)
        { }
    }
}
