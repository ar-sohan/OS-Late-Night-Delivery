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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = "data source=(localdb)\\MSSQLLocalDB; database=OS DELIVERY; integrated security=SSPI";

            string Name = textBox1.Text.Trim();
            string Age = textBox2.Text.Trim();
            string PhoneNo = textBox3.Text.Trim();
            string Email = textBox4.Text.Trim();
            string Address = textBox5.Text.Trim();
            string Password = textBox6.Text.Trim();



            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Age) || string.IsNullOrWhiteSpace(PhoneNo) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Address) || string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("All fields must be filled out.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "INSERT INTO C (Name, Age,PhoneNo,Email,Address,Password) VALUES (@Name, @Age,@PhoneNo,@Email, @Address,@Password)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    
                    command.Parameters.AddWithValue("@Name", Name);
                    command.Parameters.AddWithValue("@Age", Age);
                    command.Parameters.AddWithValue("@PhoneNo", PhoneNo);
                    command.Parameters.AddWithValue("@Email",  Email);
                    command.Parameters.AddWithValue("@Address", Address);
                    command.Parameters.AddWithValue("@Password", Password);


                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Profile created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Hide();
                        
                    }
                    else
                    {
                        MessageBox.Show("Failed to create the profile. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
