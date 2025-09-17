using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace OS_LATE_NIGHT_DELIVERY
{
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();
            f1.Show();
        }

        private void button2_Click(object sender, EventArgs e)

        {
            string alertId = textBox1.Text.Trim();
            string time = textBox2.Text.Trim();
            string details = richTextBox1.Text.Trim();

            if (string.IsNullOrEmpty(alertId) || string.IsNullOrEmpty(time) || string.IsNullOrEmpty(details))
            {
                MessageBox.Show("ALL FIELDS MUST BE FILLED.", "INPUT ERROR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = "data source=(localdb)\\MSSQLLocalDB; database=OS DELIVERY; integrated security=SSPI";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "INSERT INTO ALERT ([ALERT_ID], [TIME], [DETAILS]) VALUES (@AlertId, @Time, @Details)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@AlertId", alertId);
                        command.Parameters.AddWithValue("@Time", time);
                        command.Parameters.AddWithValue("@Details", details);
                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("SUCCESSFULLY SENT.", "DONE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ERROR: " + ex.Message, "DATABASE ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}