using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Drawing ;
namespace spring_2026_saif_zain

{
    public partial class ViewPatients : Form
    {
        // =====================================================
        // DATABASE CONNECTION
        // =====================================================
        private string connectionString = @"Data Source=Clinic.db;Version=3;";

        public ViewPatients()
        {
            InitializeComponent();

            // ربط الحدث بالكود مباشرة
            dataGridView1.CellMouseDown += dataGridView1_CellMouseDown;
        }

        // =====================================================
        // FORM LOAD
        // =====================================================
        private void ViewPatients_Load(object sender, EventArgs e)
        {
            SetupGrid();
            LoadPatients();
            dataGridView1.ClearSelection();
        }

        // =====================================================
        // SETUP GRID
        // =====================================================
        private void SetupGrid()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.AutoGenerateColumns = false;

            // الأعمدة
            dataGridView1.Columns.Add("ID", "ID");
            dataGridView1.Columns.Add("FullName", "Full Name");
            dataGridView1.Columns.Add("Phone", "Phone");
            dataGridView1.Columns.Add("Gender", "Gender");
            dataGridView1.Columns.Add("Address", "Address");
            dataGridView1.Columns.Add("BloodType", "Blood Type");

            // خصائص الجدول
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.EditMode = DataGridViewEditMode.EditProgrammatically;

            // تثبيت الألوان الأساسية لمنع اختفاء النصوص في الوضع الطبيعي والتحديد
            dataGridView1.DefaultCellStyle.BackColor = Color.White;
            dataGridView1.DefaultCellStyle.ForeColor = Color.Black;
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.LightBlue;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Black;

            dataGridView1.ClearSelection();
        }

        // =====================================================
        // LOAD ALL PATIENTS
        // =====================================================
        private void LoadPatients()
        {
            try
            {
                dataGridView1.Rows.Clear();

                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                    SELECT
                        PatientID,
                        FullName,
                        Phone,
                        Gender,
                        Address,
                        BloodType
                    FROM Patients
                    ORDER BY PatientID ASC";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dataGridView1.Rows.Add(
                                reader["PatientID"].ToString(),
                                reader["FullName"].ToString(),
                                reader["Phone"].ToString(),
                                reader["Gender"].ToString(),
                                reader["Address"].ToString(),
                                reader["BloodType"].ToString()
                            );
                        }
                    }
                }

                dataGridView1.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error Loading Data:\n" + ex.Message,
                    "ERROR",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // SEARCH BY ID ONLY
        // =====================================================
        private void show_Click(object sender, EventArgs e)
        {
            try
            {
                string search = textBox1.Text.Trim();

                if (string.IsNullOrWhiteSpace(search))
                {
                    MessageBox.Show(
                        "Enter Patient ID First.",
                        "Warning",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(search, out int patientId))
                {
                    MessageBox.Show(
                        "Patient ID Must Be Number Only.",
                        "Warning",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                dataGridView1.Rows.Clear();

                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                    SELECT
                        PatientID,
                        FullName,
                        Phone,
                        Gender,
                        Address,
                        BloodType
                    FROM Patients
                    WHERE PatientID = @search";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@search", patientId);

                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.HasRows)
                            {
                                MessageBox.Show(
                                    "No Patient Found.",
                                    "Search",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                                return;
                            }

                            while (reader.Read())
                            {
                                dataGridView1.Rows.Add(
                                    reader["PatientID"].ToString(),
                                    reader["FullName"].ToString(),
                                    reader["Phone"].ToString(),
                                    reader["Gender"].ToString(),
                                    reader["Address"].ToString(),
                                    reader["BloodType"].ToString()
                                );
                            }
                        }
                    }
                }

                dataGridView1.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Search Error:\n" + ex.Message,
                    "ERROR",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // SHOW ALL (المعدلة لإظهار كل شيء فوراً وبشكل صحيح)
        // =====================================================
        private void all_Click(object sender, EventArgs e)
        {
            // 1. تفريغ خانة البحث
            textBox1.Clear();

            // 2. الحركة الحاسمة: مسح الصفوف تماماً وتصفير الذاكرة الداخلية للجدول
            dataGridView1.Rows.Clear();

            // 3. استدعاء الدالة المعتمدة لديك لجلب البيانات من القاعدة
            LoadPatients();

            // 4. تثبيت الألوان بشكل صارم حتى لا يجرؤ أي سطر على الاختفاء
            dataGridView1.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            dataGridView1.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            dataGridView1.DefaultCellStyle.BackColor = System.Drawing.Color.White;

            // 5. إزالة أي مؤشر أو تحديد تلقائي قد يتسبب في العبث بالأسطر
            dataGridView1.CurrentCell = null;
            dataGridView1.ClearSelection();

            // 6. إجبار نظام التشغيل على إعادة ترتيب ورسم الجدول فوراً وبشكل صحيح
            dataGridView1.Update();
            dataGridView1.Refresh();
        }

        // =====================================================
        // DELETE
        // =====================================================
        private void delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show(
                        "Please Select Patient First.",
                        "Warning",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (dataGridView1.SelectedRows[0].Cells[0].Value == null)
                {
                    MessageBox.Show(
                        "Invalid Selection.",
                        "Warning",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);

                DialogResult result = MessageBox.Show(
                        "Delete This Patient?",
                        "Confirm",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                if (result == DialogResult.No)
                    return;

                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string query = "DELETE FROM Patients WHERE PatientID=@id";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Patient Deleted Successfully.",
                    "Done",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadPatients();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Delete Error:\n" + ex.Message,
                    "ERROR",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // منع تحديد الفراغات وتحسين أداء الضغط
        // =====================================================
        private void dataGridView1_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                dataGridView1.ClearSelection();
                return;
            }

            object value = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;

            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                dataGridView1.ClearSelection();
                return;
            }

            dataGridView1.ClearSelection();
            dataGridView1.Rows[e.RowIndex].Selected = true;
        }

        // =====================================================
        // DASHBOARD
        // =====================================================
        private void button1_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.WindowState = FormWindowState.Maximized;
            dashboard.Show();
            this.Hide();
        }

        // =====================================================
        // EMPTY EVENTS
        // =====================================================
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void button3_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}
