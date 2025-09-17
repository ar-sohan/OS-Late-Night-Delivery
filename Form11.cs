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
    public partial class Form11 : Form
    {
        public Form11()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form10 f10 = new Form10();
            f10.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form8 f8 = new Form8();
            f8.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form12 f12 = new Form12();
            f12.Show();
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            List<string> selectedFuelItems = new List<string>();

            if (checkBox1.Checked) selectedFuelItems.Add("P1 LITER");
            if (checkBox2.Checked) selectedFuelItems.Add("P2 LITER");
            if (checkBox3.Checked) selectedFuelItems.Add("P3 LITER");
            if (checkBox4.Checked) selectedFuelItems.Add("D1 LITER");
            if (checkBox5.Checked) selectedFuelItems.Add("D2 LITER");
            if (checkBox6.Checked) selectedFuelItems.Add("D3 LITER");

            if (selectedFuelItems.Count == 0)
            {
                MessageBox.Show("PLEASE SELECT AT LEAST ONE FUEL ITEM.", "SELECTION REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Form16 f16 = new Form16(selectedFuelItems);
            f16.Show();
            this.Hide();
        }
    }
}
