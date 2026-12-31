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
    public partial class Book_Appointment : Form
    {
        // Connection String
        string connectionString =
            @"Data Source=Clinic.db;Version=3;";

        public Book_Appointment()
        {
            InitializeComponent();
        }

        // =====================================================
        // FORM LOAD
        // =====================================================
        private void Book_Appointment_Load(object sender, EventArgs e)
        {
            // DataGridView Columns
            dataGridView1.ColumnCount = 6;

            dataGridView1.Columns[0].Name = "Patient";
            dataGridView1.Columns[1].Name = "Date";
            dataGridView1.Columns[2].Name = "Status";
            dataGridView1.Columns[3].Name = "Doctor";
            dataGridView1.Columns[4].Name = "Time";
            dataGridView1.Columns[5].Name = "Notes";

            LoadPatients();
            LoadDoctors();

            cmbStatus.Items.Add("Pending");
            cmbStatus.Items.Add("Completed");
            cmbStatus.Items.Add("Canceled");

            cmbTime.Items.Add("09:00 AM");
            cmbTime.Items.Add("10:00 AM");
            cmbTime.Items.Add("11:00 AM");
            cmbTime.Items.Add("12:00 PM");
            cmbTime.Items.Add("01:00 PM");
            cmbTime.Items.Add("02:00 PM");

            LoadAppointments();
        }

        // =====================================================
        // LOAD PATIENTS
        // =====================================================
        private void LoadPatients()
        {
            try
            {
                using (SQLiteConnection conn =
                    new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string query =
                        "SELECT FullName FROM Patients";

                    SQLiteCommand cmd =
                        new SQLiteCommand(query, conn);

                    SQLiteDataReader reader =
                        cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        cmbPatient.Items.Add(
                            reader["FullName"].ToString()
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // =====================================================
        // LOAD DOCTORS
        // =====================================================
        private void LoadDoctors()
        {
            try
            {
                using (SQLiteConnection conn =
                    new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string query =
                        "SELECT DoctorName FROM Doctors";

                    SQLiteCommand cmd =
                        new SQLiteCommand(query, conn);

                    SQLiteDataReader reader =
                        cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        cmbDoctor.Items.Add(
                            reader["DoctorName"].ToString()
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // =====================================================
        // BOOK APPOINTMENT
        // =====================================================
        private void BookAppointment_Click(object sender, EventArgs e)
        {
            try
            {
                // Check Empty Fields
                if (cmbPatient.Text == "" ||
                    cmbDoctor.Text == "" ||
                    cmbStatus.Text == "" ||
                    cmbTime.Text == "")
                {
                    MessageBox.Show("Please fill all fields!");
                    return;
                }

                using (SQLiteConnection conn =
                    new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                INSERT INTO Appointments
                (
                    PatientName,
                    DoctorName,
                    AppointmentDate,
                    Status,
                    Time,
                    Notes
                )
                VALUES
                (
                    @PatientName,
                    @DoctorName,
                    @AppointmentDate,
                    @Status,
                    @Time,
                    @Notes
                )";

                    SQLiteCommand cmd =
                        new SQLiteCommand(query, conn);

                    cmd.Parameters.AddWithValue(
                        "@PatientName",
                        cmbPatient.Text
                    );

                    cmd.Parameters.AddWithValue(
                        "@DoctorName",
                        cmbDoctor.Text
                    );

                    cmd.Parameters.AddWithValue(
                        "@AppointmentDate",
                        dateTimePicker1.Value.Date
                    );

                    cmd.Parameters.AddWithValue(
                        "@Status",
                        cmbStatus.Text
                    );

                    cmd.Parameters.AddWithValue(
                        "@Time",
                        cmbTime.Text
                    );

                    cmd.Parameters.AddWithValue(
                        "@Notes",
                        txtNotes.Text
                    );

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show(
                    "Appointment Booked Successfully!"
                );

                LoadAppointments();

                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error : " + ex.Message
                );
            }
        }

        // =====================================================
        // LOAD APPOINTMENTS TO GRID
        // =====================================================
        private void LoadAppointments()
        {
            try
            {
                dataGridView1.Rows.Clear();

                using (SQLiteConnection conn =
                    new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    string query =
                        "SELECT * FROM Appointments";

                    SQLiteCommand cmd =
                        new SQLiteCommand(query, conn);

                    SQLiteDataReader reader =
                        cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        dataGridView1.Rows.Add(
                            reader["PatientName"].ToString(),
                            Convert.ToDateTime(
                                reader["AppointmentDate"]
                            ).ToShortDateString(),
                            reader["Status"].ToString(),
                            reader["DoctorName"].ToString(),
                            reader["Time"].ToString(),
                            reader["Notes"].ToString()
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // =====================================================
        // CLEAR
        // =====================================================
        private void ClearFields()
        {
            cmbPatient.Text = "";
            cmbDoctor.Text = "";
            cmbStatus.Text = "";
            cmbTime.Text = "";

            txtNotes.Clear();

            dateTimePicker1.Value = DateTime.Now;
        }

        private void clear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // =====================================================
        // DASHBOARD
        // =====================================================
        private void button1_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();

            dashboard.WindowState =
                FormWindowState.Maximized;

            dashboard.Show();

            this.Close();
        }

        // =====================================================
        // ADD BUTTON
        // =====================================================
        private void button2_Click(object sender, EventArgs e)
        {
            BookAppointment_Click(sender, e);
        }
    }
}
