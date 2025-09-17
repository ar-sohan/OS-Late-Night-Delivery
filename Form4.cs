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

namespace OS_LATE_NIGHT_DELIVERY
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string USER = textBox1.Text;
            string PASS = textBox2.Text;

            if (string.IsNullOrWhiteSpace(USER) || string.IsNullOrWhiteSpace(PASS))
            {
                MessageBox.Show("PLEASE ENTER BOTH USER AND PASS", "VALIDATION ERROR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = "data source=(localdb)\\MSSQLLocalDB; database=OS DELIVERY; integrated security=SSPI";

            string query = "SELECT COUNT(*) FROM A WHERE [USER] = @USER AND [PASS] = @PASS";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@USER", USER);
                    command.Parameters.AddWithValue("@PASS", PASS);

                    connection.Open();

                    int count = (int)command.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("LOGIN SUCCESSFUL!", "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Hide();
                        
                        Form15 f15 = new Form15();
                        f15.Show();

                    }
                    else
                    {
                        MessageBox.Show("INVALID USER OR PASS.", "LOGIN FAILED", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();
            f1.Show();
        }
    }
}
