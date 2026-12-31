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
    public partial class Doctors_Management : Form
    {
        private string connectionString = @"Data Source=Clinic.db;Version=3;Journal Mode=Wal;Pooling=True;";

        public Doctors_Management()
        {
            InitializeComponent();
        }

        private void Doctors_Management_Load(object sender, EventArgs e)
        {
            CreateDoctorsTable();
            LoadDoctorsToGrid();
        }

        // ====================== إنشاء جدول الأطباء ======================
        private void CreateDoctorsTable()
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                    CREATE TABLE IF NOT EXISTS Doctors (
                        DoctorID INTEGER PRIMARY KEY AUTOINCREMENT,
                        DoctorName TEXT NOT NULL,
                        Specialization TEXT,
                        Phone TEXT,
                        Fee DECIMAL(10,2),
                        WorkingDays TEXT,
                        CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP
                    )";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                        cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في إنشاء جدول الأطباء:\n" + ex.Message);
            }
        }

        // ====================== تحميل الأطباء في الجدول ======================
        private void LoadDoctorsToGrid()
        {
            try
            {
                dataGridView1.Rows.Clear();

                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT DoctorID, DoctorName, Specialization, Fee, WorkingDays FROM Doctors";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dataGridView1.Rows.Add(
                                reader["DoctorName"],
                                reader["Specialization"],
                                reader["Fee"],
                                reader["WorkingDays"]
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل الأطباء:\n" + ex.Message);
            }
        }

        private string GetSelectedDays()
        {
            string days = "";
            if (chkSun.Checked) days += "Sun, ";
            if (chkMon.Checked) days += "Mon, ";
            if (chkTue.Checked) days += "Tue, ";
            if (chkWed.Checked) days += "Wed, ";
            if (chkThu.Checked) days += "Thu, ";
            if (chkFri.Checked) days += "Fri, ";
            if (chkSat.Checked) days += "Sat, ";

            return days.TrimEnd(',', ' ');
        }

        private void ClearFields()
        {
            txtDoctorName.Clear();
            txtSpecialization.Clear();
            free.Clear();

            // تنظيف ComboBox الـ Phone بشكل أقوى
            comboPHO.SelectedIndex = -1;
            comboPHO.Text = "";
            comboPHO.SelectedText = "";

            // تنظيف CheckBoxes
            chkSun.Checked = false;
            chkMon.Checked = false;
            chkTue.Checked = false;
            chkWed.Checked = false;
            chkThu.Checked = false;
            chkFri.Checked = false;
            chkSat.Checked = false;
        }

        // ====================== إضافة طبيب ======================
        private void add_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDoctorName.Text) || string.IsNullOrWhiteSpace(txtSpecialization.Text))
            {
                MessageBox.Show("يرجى إدخال اسم الطبيب والتخصص", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO Doctors 
                    (DoctorName, Specialization, Phone, Fee, WorkingDays) 
                    VALUES (@name, @spec, @phone, @fee, @days)";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtDoctorName.Text.Trim());
                        cmd.Parameters.AddWithValue("@spec", txtSpecialization.Text.Trim());
                        cmd.Parameters.AddWithValue("@phone", comboPHO.Text);
                        cmd.Parameters.AddWithValue("@fee", decimal.TryParse(free.Text, out decimal f) ? f : 0);
                        cmd.Parameters.AddWithValue("@days", GetSelectedDays());

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("✅ تم إضافة الطبيب بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadDoctorsToGrid();   // تحديث الجدول
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء الإضافة:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====================== حذف طبيب ======================
        private void delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار طبيب لحذفه", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("هل أنت متأكد من حذف هذا الطبيب؟", "تأكيد الحذف",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // للحذف الحقيقي نحتاج DoctorID، لكن حالياً نعتمد على الاسم (ممكن تحسين لاحقاً)
                try
                {
                    string doctorName = dataGridView1.CurrentRow.Cells[0].Value.ToString();

                    using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                    {
                        conn.Open();
                        using (SQLiteCommand cmd = new SQLiteCommand("DELETE FROM Doctors WHERE DoctorName = @name", conn))
                        {
                            cmd.Parameters.AddWithValue("@name", doctorName);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("✅ تم حذف الطبيب بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDoctorsToGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ أثناء الحذف:\n" + ex.Message);
                }
            }
        }

        // ====================== تعديل طبيب ======================
        private void update_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار طبيب من الجدول أولاً", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string oldName = dataGridView1.CurrentRow.Cells[0].Value.ToString();

                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE Doctors SET 
                    DoctorName = @name,
                    Specialization = @spec,
                    Phone = @phone,
                    Fee = @fee,
                    WorkingDays = @days
                    WHERE DoctorName = @oldName";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtDoctorName.Text.Trim());
                        cmd.Parameters.AddWithValue("@spec", txtSpecialization.Text.Trim());
                        cmd.Parameters.AddWithValue("@phone", comboPHO.Text);
                        cmd.Parameters.AddWithValue("@fee", decimal.TryParse(free.Text, out decimal f) ? f : 0);
                        cmd.Parameters.AddWithValue("@days", GetSelectedDays());
                        cmd.Parameters.AddWithValue("@oldName", oldName);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("✅ تم تحديث بيانات الطبيب بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDoctorsToGrid();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء التحديث:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clear_Click(object sender, EventArgs e) => ClearFields();

        private void button1_Click(object sender, EventArgs e)   // F_Dashboard
        {
            this.Hide();
            Dashboard dashboard = new Dashboard();
            dashboard.WindowState = FormWindowState.Maximized;
            dashboard.Show();
        }

        // دوال فارغة لإصلاح الأخطاء في الـ Designer
        private void label4_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
    }

}
