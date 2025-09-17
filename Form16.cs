using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OS_LATE_NIGHT_DELIVERY
{
    public partial class Form16 : Form
    {
        List<string> selectedItems;

        Dictionary<string, int> itemPrices = new Dictionary<string, int>
        {

            { "PIZZA", 200 }, { "MOMOS", 150 }, { "PASTA", 180 },
            { "BIRYANI", 220 }, { "GRILL", 250 }, { "CHICKEN FRY", 190 },


            { "P1 LITER", 121 }, { "P2 LITER", 242 }, { "P3 LITER", 363 },
            { "D1 LITER", 102 }, { "D2 LITER", 204 }, { "D3 LITER", 306 },


            { "NAPA", 12 }, { "SECLO", 60 }, { "ACE", 16 },
            { "HISTACIN", 3 }, { "FEXO", 90 }, { "AMODIS", 17 }
        };

        public Form16(List<string> items)
        {
            InitializeComponent();
            selectedItems = items;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = "data source=(localdb)\\MSSQLLocalDB; database=OS DELIVERY; integrated security=SSPI";

            string phoneNo = textBox1.Text.Trim();
            string address = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(phoneNo) || string.IsNullOrEmpty(address))
            {
                MessageBox.Show("PLEASE ENTER BOTH PHONE NUMBER AND ADDRESS.", "INPUT REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedItems == null || selectedItems.Count == 0)
            {
                MessageBox.Show("NO ITEMS SELECTED FROM PREVIOUS FORMS.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                foreach (string item in selectedItems)
                {
                    int price = itemPrices.ContainsKey(item) ? itemPrices[item] : 0;

                    string query = "INSERT INTO MAIN ([ITEM NAME], [PRICE], [PHONE NO], [ADDRESS]) VALUES (@ITEMNAME, @PRICE, @PHONENO, @ADDRESS)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ITEMNAME", item);
                        command.Parameters.AddWithValue("@PRICE", price);
                        command.Parameters.AddWithValue("@PHONENO", phoneNo);
                        command.Parameters.AddWithValue("@ADDRESS", address);
                        command.ExecuteNonQuery();
                    }
                }
            }

            string itemList = string.Join("\n", selectedItems);
            MessageBox.Show("ADDED TO DATABASE:\n" + itemList + "\n\nPHONE: " + phoneNo + "\nADDRESS: " + address, "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form14 f14 = new Form14();
            f14.Show();
            this.Close();
        }
    }
}