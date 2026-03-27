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
    public partial class IOrders : Form
    {
        public NpgsqlConnection con;
        DataTable dt = new DataTable();
        DataSet ds = new DataSet();
        public IOrders(NpgsqlConnection con)
        {
            InitializeComponent();
            this.con = con;
        }

        private void IOrders_Load(object sender, EventArgs e)
        {
            String sql = "Select id, name from Clients";
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, con);
            ds.Reset();
            da.Fill(ds);
            dt = ds.Tables[0];
            comboBox1.DataSource = dt;
            comboBox1.DisplayMember = "name";
            comboBox1.Text = "клиент";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int indexItem1 = comboBox1.SelectedIndex;
            int id1 = (int)dt.Rows[indexItem1].ItemArray[0];
            NpgsqlCommand command = new NpgsqlCommand("INSERT INTO Orders(date, client_id) VALUES (:date, :client_id)", con);
            command.Parameters.AddWithValue("date", dateTimePicker1.Value);
            command.Parameters.AddWithValue("client_id", id1);
            command.ExecuteNonQuery();
            Close();
        }
    }
}
