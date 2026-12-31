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

    

    public partial class AADDpatient : Form
    {
        public AADDpatient()
        {
            InitializeComponent();
        }

        private void addpatient_Load(object sender, EventArgs e)
        {
            // يمكنك إضافة أي شيء تريده عند تحميل الفورم
            Male.Checked = true; // افتراضي ذكر
        }

        private void SavePatient_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("الرجاء إدخال الاسم الأول والأخير", "تنبيه",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SQLiteConnection conn = new SQLiteConnection("Data Source=Clinic.db;Version=3;"))
                {
                    conn.Open();

                    string query = @"
                    INSERT INTO Patients 
                    (FullName, Phone, DateOfBirth, Gender, Address, BloodType, 
                     HasDiabetes, HasHypertension, HasHeartDisease, HasAllergy)
                    VALUES 
                    (@FullName, @Phone, @DateOfBirth, @Gender, @Address, @BloodType,
                     @HasDiabetes, @HasHypertension, @HasHeartDisease, @HasAllergy)";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        string fullName = txtFirstName.Text.Trim() + " " + txtLastName.Text.Trim();

                        cmd.Parameters.AddWithValue("@FullName", fullName);
                        cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@DateOfBirth", dtpDateOfBirth.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@Gender", Male.Checked ? "Male" : "Female");
                        cmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@BloodType", comboBox1blood?.Text ?? "");

                        cmd.Parameters.AddWithValue("@HasDiabetes", chkDiabetes.Checked ? 1 : 0);
                        cmd.Parameters.AddWithValue("@HasHypertension", chkHypertension.Checked ? 1 : 0);
                        cmd.Parameters.AddWithValue("@HasHeartDisease", chkHeart.Checked ? 1 : 0);
                        cmd.Parameters.AddWithValue("@HasAllergy", chkAllergy.Checked ? 1 : 0);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("تم حفظ بيانات المريض بنجاح!", "نجح",
                               MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();   // تنظيف الحقول
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء حفظ المريض:\n" + ex.Message, "خطأ",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPhone.Clear();
            txtAddress.Clear();

            dtpDateOfBirth.Value = DateTime.Now;
            if (comboBox1blood != null) comboBox1blood.SelectedIndex = -1;

            chkDiabetes.Checked = false;
            chkHypertension.Checked = false;
            chkHeart.Checked = false;
            chkAllergy.Checked = false;

            Male.Checked = true;
        }

        private void clear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();   // أو this.Hide();

            Dashboard dashboard = new Dashboard();
            dashboard.WindowState = FormWindowState.Maximized;
            dashboard.Show();
        }

        private void close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ====================== الأحداث الفارغة ======================
        private void firstname_TextChanged(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void checkBox2_CheckedChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }
    }
}
