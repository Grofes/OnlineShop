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
using Spire.Xls;

namespace OnlineShopBD
{
    public partial class Num3 : Form
    {
        public NpgsqlConnection con;
        public Num3(NpgsqlConnection con)
        {
            InitializeComponent();
            this.con = con;
        }

        private void Num3_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Получение заказов по дате
            DataTable dt = new DataTable();
            DataSet ds = new DataSet();

            String sql = "Select Clients.name, Orders.total_amount from Orders join Clients on Orders.client_id=Clients.id where date>=:date1 and date<=:date2";
            NpgsqlDataAdapter da = new NpgsqlDataAdapter();
            da.SelectCommand = new NpgsqlCommand(sql, con);
            da.SelectCommand.Parameters.AddWithValue("date1", dateTimePicker1.Value.Date);
            da.SelectCommand.Parameters.AddWithValue("date2", dateTimePicker2.Value.Date);
            ds.Reset();
            da.Fill(ds);
            dt = ds.Tables[0];

            // Сумма кол-ва одинаковых товаров
            for (int i = 0; i < dt.Rows.Count - 1; i++)
            {
                for (int j = i + 1; j < dt.Rows.Count; j++)
                {
                    if (dt.Rows[i].ItemArray[0].ToString() == dt.Rows[j].ItemArray[0].ToString())
                    {
                        int sum = Int32.Parse(dt.Rows[i].ItemArray[1].ToString()) + Int32.Parse(dt.Rows[j].ItemArray[1].ToString());
                        dt.Rows[i]["total_amount"] = sum.ToString();

                        dt.Rows[j].Delete();
                        dt.AcceptChanges();
                        j--;
                    }
                }
            }

            dataGridView1.DataSource = dt;
            dataGridView1.Columns[0].HeaderText = "Имя клиент";
            dataGridView1.Columns[1].HeaderText = "Общая сумма";
            this.StartPosition = FormStartPosition.CenterScreen;
        }
    }
}
