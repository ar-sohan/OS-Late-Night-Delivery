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
    public partial class Form14 : Form
    {
        public Form14()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked || radioButton2.Checked)
            {


                Form9 f9 = new Form9();
                f9.Show();
                this.Close();
            }
            else if (radioButton3.Checked)
            {

                MessageBox.Show("ORDER SUCCESSFUL! THANKS FOR ORDERING.", "CONFIRMATION", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {

                MessageBox.Show("PLEASE SELECT A PAYMENT METHOD.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form8 f8 = new Form8();
            f8.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string enteredCode = textBox1.Text.Trim();
            string connectionString = "data source=(localdb)\\MSSQLLocalDB; database=OS DELIVERY; integrated security=SSPI";

            if (string.IsNullOrEmpty(enteredCode))
            {
                MessageBox.Show("PLEASE ENTER A PROMOCODE", "FAILED", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT VALUE FROM DISCOUNT WHERE PROMOCODE = @PROMOCODE";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@PROMOCODE", enteredCode);

                    object result = command.ExecuteScalar();

                    if (result != null)
                    {
                        string discountValue = result.ToString();
                        MessageBox.Show($"PROMOCODE APPLIED! YOU GOT {discountValue}% DISCOUNT.");
                        
                    }
                    else
                    {
                        MessageBox.Show("INVALID PROMOCODE");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ERROR" + ex.Message);
                }
            }
        }
    }
}
    

