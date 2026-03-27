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
    public partial class IOrderInfo : Form
    {
        public NpgsqlConnection con;
        DataTable dt1 = new DataTable();
        DataTable dt2 = new DataTable();
        DataSet ds1 = new DataSet();
        DataSet ds2 = new DataSet();
        public IOrderInfo(NpgsqlConnection con)
        {
            InitializeComponent();
            this.con = con;
        }

        private void IOrderInfo_Load(object sender, EventArgs e)
        {
            String sql1 = "Select id from Orders";
            NpgsqlDataAdapter da1 = new NpgsqlDataAdapter(sql1, con);
            ds1.Reset();
            da1.Fill(ds1);
            dt1 = ds1.Tables[0];
            comboBox1.DataSource = dt1;
            comboBox1.DisplayMember = "id";
            comboBox1.Text = "номер";

            String sql2 = "Select id, name from Products";
            NpgsqlDataAdapter da2 = new NpgsqlDataAdapter(sql2, con);
            ds2.Reset();
            da2.Fill(ds2);
            dt2 = ds2.Tables[0];
            comboBox2.DataSource = dt2;
            comboBox2.DisplayMember = "name";
            comboBox2.Text = "товар";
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
            NpgsqlCommand command = new NpgsqlCommand("INSERT INTO OrderInfo(order_id, product_id, quantity, price) VALUES (:order_id, :product_id, :quantity, :price)", con);
            command.Parameters.AddWithValue("order_id", id1);
            command.Parameters.AddWithValue("product_id", id2);
            command.Parameters.AddWithValue("quantity", Int32.Parse(textBox1.Text));
            command.Parameters.AddWithValue("price", Int32.Parse(textBox2.Text)* Int32.Parse(textBox1.Text));
            command.ExecuteNonQuery();
            Close();
        }
    }
}
