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
    public partial class Form12 : Form
    {
        public Form12()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            List<string> selectedMedicineItems = new List<string>();

            if (checkBox1.Checked) selectedMedicineItems.Add("NAPA");
            if (checkBox2.Checked) selectedMedicineItems.Add("SECLO");
            if (checkBox3.Checked) selectedMedicineItems.Add("ACE");
            if (checkBox4.Checked) selectedMedicineItems.Add("HISTACIN");
            if (checkBox5.Checked) selectedMedicineItems.Add("FEXO");
            if (checkBox6.Checked) selectedMedicineItems.Add("AMODIS");

            if (selectedMedicineItems.Count == 0)
            {
                MessageBox.Show("PLEASE SELECT AT LEAST ONE MEDICINE ITEM.", "SELECTION REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Form16 f16 = new Form16(selectedMedicineItems);
            f16.Show();
            this.Hide();
        }


        private void button2_Click(object sender, EventArgs e)
        {
            Form11 f11 = new Form11();
            f11.Show();
            this.Close();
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
    }
}
