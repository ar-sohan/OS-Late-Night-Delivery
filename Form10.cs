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
    public partial class Form10 : Form
    {
        public Form10()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form11 f11 = new Form11();
            f11.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form13 f13 = new Form13();
            f13.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form8 f8 = new Form8();
            f8.Show();
            this.Close();
        }


        private void button4_Click(object sender, EventArgs e)

        {
            List<string> selectedFoodItems = new List<string>();

            if (checkBox1.Checked) selectedFoodItems.Add("PIZZA");
            if (checkBox2.Checked) selectedFoodItems.Add("MOMOS");
            if (checkBox3.Checked) selectedFoodItems.Add("PASTA");
            if (checkBox4.Checked) selectedFoodItems.Add("BIRYANI");
            if (checkBox5.Checked) selectedFoodItems.Add("GRILL");
            if (checkBox6.Checked) selectedFoodItems.Add("CHICKEN FRY");

            if (selectedFoodItems.Count == 0)
            {
                MessageBox.Show("PLEASE SELECT AT LEAST ONE FOOD ITEM.", "SELECTION REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            Form16 f16 = new Form16(selectedFoodItems);
            f16.Show();
            this.Hide();
        }
    }
}