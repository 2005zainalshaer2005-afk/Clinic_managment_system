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
    public partial class Form11 : Form
    {
        public Form11()
        {
            InitializeComponent();
        }

        private void login_Click(object sender, EventArgs e)
        {

            string username = txtUsername.Text.Trim();
            string password = TEXTBOXpassoward.Text.Trim();   // اسم الـ TextBox عندك

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("الرجاء إدخال اسم المستخدم وكلمة المرور",
                               "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SQLiteConnection conn = new SQLiteConnection("Data Source=Clinic.db;Version=3;"))
                {
                    conn.Open();

                    string query = "SELECT COUNT(*) FROM Users WHERE Username = @user AND Password = @pass";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", username);
                        cmd.Parameters.AddWithValue("@pass", password);

                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        if (count > 0)
                        {
                            Dashboard dashboard = new Dashboard();
                            dashboard.WindowState = FormWindowState.Maximized;
                            dashboard.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة",
                                           "خطأ في تسجيل الدخول",
                                           MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ: " + ex.Message, "خطأ",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CreateDatabaseAndTable()
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection("Data Source=Clinic.db;Version=3;"))
                {
                    conn.Open();

                    string sql = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT NOT NULL UNIQUE,
                    Password TEXT NOT NULL,
                    FullName TEXT,
                    Role TEXT
                );

                -- إضافة حساب Admin افتراضي
                INSERT OR IGNORE INTO Users (Username, Password, FullName, Role) 
                VALUES ('a', '1', 'المدير', 'Admin');
 INSERT OR IGNORE INTO Users (Username, Password, FullName, Role) 
                VALUES ('b', '1', 'DR', '2');
 INSERT OR IGNORE INTO Users (Username, Password, FullName, Role) 
                VALUES ('c', '1', 'DR', 'An');
 INSERT OR IGNORE INTO Users (Username, Password, FullName, Role) 
                VALUES ('d', '1', 'المدير4', 'DRAmin');
 INSERT OR IGNORE INTO Users (Username, Password, FullName, Role) 
                VALUES ('e', '1', 'المدير3', 'Admin');
 INSERT OR IGNORE INTO Users (Username, Password, FullName, Role) 
                VALUES ('f', '1', 'المدير6', '2Admin');
 INSERT OR IGNORE INTO Users (Username, Password, FullName, Role) 
                VALUES ('g', '1', 'المدير', 'Admin');
 INSERT OR IGNORE INTO Users (Username, Password, FullName, Role) 
                VALUES ('h', '1', 'المدير7', '2Admin');
            ";

                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في إنشاء قاعدة البيانات: " + ex.Message);
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form11_Load(object sender, EventArgs e)
        {
            CreateDatabaseAndTable();
        }
    }
}
