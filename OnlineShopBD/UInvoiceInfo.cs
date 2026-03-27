using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace OnlineShopBD
{
    public partial class UInvoiceInfo : Form
    {
        public NpgsqlConnection con;
        int id;
        int indexRow1;
        int indexRow2;
        DataTable dt1 = new DataTable();
        DataTable dt2 = new DataTable();
        DataSet ds1 = new DataSet();
        DataSet ds2 = new DataSet();
        public UInvoiceInfo(NpgsqlConnection con, int id, int indexRow1, int indexRow2)
        {
            InitializeComponent();
            this.con = con;
            this.id = id;
            this.indexRow1 = indexRow1;
            this.indexRow2 = indexRow2;

            NpgsqlCommand command = new NpgsqlCommand("SELECT * FROM InvoiceInfo where id=:id", con);
            command.Parameters.AddWithValue("id", id);
            var reader = command.ExecuteReader();
            reader.Read();
            textBox1.Text = reader.GetInt32(3).ToString();
            textBox2.Text = reader.GetInt32(4).ToString();
            reader.Close();
        }

        private void UInvoiceInfo_Load(object sender, EventArgs e)
        {
            String sql1 = "Select id from Invoices";
            NpgsqlDataAdapter da1 = new NpgsqlDataAdapter(sql1, con);
            ds1.Reset();
            da1.Fill(ds1);
            dt1 = ds1.Tables[0];
            comboBox1.DataSource = dt1;
            comboBox1.DisplayMember = "id";

            for (int i = 0; i < dt1.Rows.Count; i++)
                if ((int)dt1.Rows[i].ItemArray[0] == indexRow1)
                {
                    indexRow1 = i;
                    break;
                }

            comboBox1.SelectedIndex = indexRow1;

            String sql2 = "Select id, name from Products";
            NpgsqlDataAdapter da2 = new NpgsqlDataAdapter(sql2, con);
            ds2.Reset();
            da2.Fill(ds2);
            dt2 = ds2.Tables[0];
            comboBox2.DataSource = dt2;
            comboBox2.DisplayMember = "name";

            for (int i = 0; i < dt2.Rows.Count; i++)
                if ((int)dt2.Rows[i].ItemArray[0] == indexRow2)
                {
                    indexRow2 = i;
                    break;
                }

            comboBox2.SelectedIndex = indexRow2;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int indexItem1 = comboBox1.SelectedIndex;
            int id1 = (int)dt1.Rows[indexItem1].ItemArray[0];
            int indexItem2 = comboBox2.SelectedIndex;
            int id2 = (int)dt2.Rows[indexItem2].ItemArray[0];

            NpgsqlCommand command = new NpgsqlCommand("UPDATE Orders SET invoice_id=:invoice_id, product_id=:product_id, quantity=:quantity, price=:price where id=:id", con);
            command.Parameters.AddWithValue("id", id);
            command.Parameters.AddWithValue("invoice_id", id1);
            command.Parameters.AddWithValue("product_id", id2);
            command.Parameters.AddWithValue("quantity", Int32.Parse(textBox1.Text));
            command.Parameters.AddWithValue("price", Int32.Parse(textBox2.Text));
            command.ExecuteNonQuery();
            Close();
        }
    }
}
