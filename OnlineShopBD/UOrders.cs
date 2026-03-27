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
    public partial class UOrders : Form
    {
        public NpgsqlConnection con;
        int id;
        int indexRow;
        DataTable dt = new DataTable();
        DataSet ds = new DataSet();
        public UOrders(NpgsqlConnection con, int id, int indexRow)
        {
            InitializeComponent();
            this.con = con;
            this.id = id;
            this.indexRow = indexRow;

            NpgsqlCommand command = new NpgsqlCommand("SELECT * FROM Orders where id=:id", con);
            command.Parameters.AddWithValue("id", id);
            var reader = command.ExecuteReader();
            reader.Read();
            dateTimePicker1.Value = reader.GetDateTime(1);
            reader.Close();
        }

        private void UOrders_Load(object sender, EventArgs e)
        {
            String sql = "Select id, name from Clients";
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, con);
            ds.Reset();
            da.Fill(ds);
            dt = ds.Tables[0];
            comboBox1.DataSource = dt;
            comboBox1.DisplayMember = "name";

            for (int i = 0; i < dt.Rows.Count; i++)
                if ((int)dt.Rows[i].ItemArray[0] == indexRow)
                {
                    indexRow = i;
                    break;
                }

            comboBox1.SelectedIndex = indexRow;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int indexItem = comboBox1.SelectedIndex;
            int idClient = (int)dt.Rows[indexItem].ItemArray[0];

            NpgsqlCommand command = new NpgsqlCommand("UPDATE Orders SET date=:date, client_id=:client_id where id=:id", con);
            command.Parameters.AddWithValue("id", id);
            command.Parameters.AddWithValue("date", dateTimePicker1.Value);
            command.Parameters.AddWithValue("client_id", idClient);
            command.ExecuteNonQuery();
            Close();
        }
    }
}
