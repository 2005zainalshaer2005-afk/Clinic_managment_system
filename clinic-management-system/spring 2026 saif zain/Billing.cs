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
    public partial class Billing : Form
    {
        private string connectionString = @"Data Source=Clinic.db;Version=3;Journal Mode=Wal;Pooling=True;";

        public Billing()
        {
            InitializeComponent();
        }

        private void Billing_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Value = DateTime.Now;   // ← غير الاسم إذا كان مختلف

            CreateInvoicesTable();
            LoadDoctors();
        }

        // ====================== إنشاء الجدول ======================
        private void CreateInvoicesTable()
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string createTable = @"
                    CREATE TABLE IF NOT EXISTS Invoices (
                        InvoiceID INTEGER PRIMARY KEY AUTOINCREMENT,
                        InvoiceDate DATETIME DEFAULT CURRENT_TIMESTAMP,
                        PatientName TEXT NOT NULL,
                        DoctorName TEXT,
                        ConsultFee DECIMAL(12,2),
                        LabTests DECIMAL(12,2),
                        Medications DECIMAL(12,2),
                        DiscountPercent DECIMAL(5,2),
                        Subtotal DECIMAL(12,2),
                        DiscountAmount DECIMAL(12,2),
                        TotalDue DECIMAL(12,2)
                    )";

                    using (SQLiteCommand cmd = new SQLiteCommand(createTable, conn))
                        cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ إنشاء الجدول:\n" + ex.Message);
            }
        }

        // ====================== تحميل الأطباء ======================
        private void LoadDoctors()
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    using (SQLiteCommand cmd = new SQLiteCommand("SELECT DoctorName FROM Doctors", conn))
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        txtDoctor.Items.Clear();
                        while (reader.Read())
                            txtDoctor.Items.Add(reader["DoctorName"].ToString());
                    }
                }
            }
            catch { }
        }

        // ====================== الحساب ======================
        private void calculate_Click(object sender, EventArgs e)
        {
            decimal consult = 0, lab = 0, med = 0, disc = 0;

            decimal.TryParse(txtConsultFee.Text, out consult);
            decimal.TryParse(txtLabTests.Text, out lab);
            decimal.TryParse(txtMedications.Text, out med);
            decimal.TryParse(txtDiscount.Text, out disc);

            decimal subtotal = consult + lab + med;
            decimal discountAmount = subtotal * (disc / 100);
            decimal total = subtotal - discountAmount;

            lblSubtotal.Text = subtotal.ToString("N0") + " JD";
            lblDiscount.Text = discountAmount.ToString("N0") + " JD";
            label10.Text = total.ToString("N0") + " JD";
        }

        // ====================== حفظ الفاتورة ======================
        private void SaveInvoice_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPatient.Text) || string.IsNullOrWhiteSpace(txtConsultFee.Text))
            {
                MessageBox.Show("يرجى ملء حقل المريض ورسوم الكشف", "تحذير",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string query = @"INSERT INTO Invoices 
                (InvoiceDate, PatientName, DoctorName, ConsultFee, LabTests, Medications, 
                 DiscountPercent, Subtotal, DiscountAmount, TotalDue)
                VALUES (@d, @p, @doc, @c, @l, @m, @disc, @sub, @dam, @tot)";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@d", dateTimePicker1.Value);
                        cmd.Parameters.AddWithValue("@p", txtPatient.Text.Trim());
                        cmd.Parameters.AddWithValue("@doc", txtDoctor.Text ?? "");
                        cmd.Parameters.AddWithValue("@c", decimal.TryParse(txtConsultFee.Text, out var c) ? c : 0);
                        cmd.Parameters.AddWithValue("@l", decimal.TryParse(txtLabTests.Text, out var l) ? l : 0);
                        cmd.Parameters.AddWithValue("@m", decimal.TryParse(txtMedications.Text, out var m) ? m : 0);
                        cmd.Parameters.AddWithValue("@disc", decimal.TryParse(txtDiscount.Text, out var dis) ? dis : 0);
                        cmd.Parameters.AddWithValue("@sub", decimal.Parse(lblSubtotal.Text.Replace(" JD", "")));
                        cmd.Parameters.AddWithValue("@dam", decimal.Parse(lblDiscount.Text.Replace(" JD", "")));
                        cmd.Parameters.AddWithValue("@tot", decimal.Parse(label10.Text.Replace(" JD", "")));

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("✅ تم حفظ الفاتورة بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في الحفظ:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearAll()
        {
            txtPatient.Clear();
            txtDoctor.SelectedIndex = -1;
            txtLabTests.Clear();
            txtConsultFee.Clear();
            txtMedications.Clear();
            txtDiscount.Clear();

            lblSubtotal.Text = "0 JD";
            lblDiscount.Text = "0 JD";
            label10.Text = "0 JD";
        }

        // ====================== أزرار ======================
        private void save_Click(object sender, EventArgs e)
            => SaveInvoice_Click(sender, e);

        private void clear_Click(object sender, EventArgs e)
            => ClearAll();

        private void button1_Click(object sender, EventArgs e)   // F_Dashboard
        {
            this.Hide();
            Dashboard dashboard = new Dashboard();
            dashboard.WindowState = FormWindowState.Maximized;
            dashboard.Show();
        }

        // ====================== دوال فارغة لإصلاح الأخطاء ======================
        private void label11_Click(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }
    }
}
