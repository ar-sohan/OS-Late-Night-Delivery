using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace OS_LATE_NIGHT_DELIVERY
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form4 f4 = new Form4();
            f4.Show();
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            

            Form2 f2 = new Form2();
            f2.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Name = textBox1.Text;
            string Password = textBox2.Text;

            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("PLEASE ENTER BOTH NAME AND PASSWORD", "VALIDATION ERROR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string userType = "";
            string tableName = "";

            if (radioButton1.Checked)
            {
                userType = "CUSTOMER";
                tableName = "C";
                
            }
            else if (radioButton2.Checked)
            {
                userType = "RIDER";
                tableName = "R";

            }


            else
            {
                MessageBox.Show("PLEASE SELECT A USER TYPE (CUSTOMER OR RIDER)", "VALIDATION ERROR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = "data source=(localdb)\\MSSQLLocalDB; database=OS DELIVERY; integrated security=SSPI";
            string query = $"SELECT COUNT(*) FROM {tableName} WHERE Name = @Name AND Password COLLATE SQL_Latin1_General_CP1_CS_AS = @Password";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", Name);
                    command.Parameters.AddWithValue("@Password", Password);

                    connection.Open();
                    int count = (int)command.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show($"{userType} LOGIN SUCCESSFUL!", "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Hide();

                        if (userType == "CUSTOMER")
                        {
                            Form8 f8 = new Form8();
                            f8.Show();
                        }
                        else if (userType == "RIDER")
                        {
                            Form6 f6 = new Form6();
                            f6.Show();
                        }
                    }
                    else
                    {
                        MessageBox.Show("INVALID NAME OR PASSWORD.", "LOGIN FAILED", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            Form3 f3 = new Form3();
            f3.Show();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
