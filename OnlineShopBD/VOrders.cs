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
    public partial class VOrders : Form
    {
        public NpgsqlConnection con;
        DataTable dt1 = new DataTable();
        DataTable dt2 = new DataTable();
        DataSet ds1 = new DataSet();
        DataSet ds2 = new DataSet();
        public VOrders(NpgsqlConnection con)
        {
            InitializeComponent();
            this.con = con;
        }

        private void VOrders_Load(object sender, EventArgs e)
        {
            Update1();
            Update2();
        }

        public void Update1()
        {
            String sql1 = "Select Orders.id, Orders.date, Orders.client_id, Clients.name, Orders.total_amount from Orders join Clients on Orders.client_id=Clients.id";
            NpgsqlDataAdapter da1 = new NpgsqlDataAdapter(sql1, con);
            ds1.Reset();
            da1.Fill(ds1);
            dt1 = ds1.Tables[0];
            dataGridView1.DataSource = dt1;
            dataGridView1.Columns[0].HeaderText = "Номер";
            dataGridView1.Columns[1].HeaderText = "Дата";
            dataGridView1.Columns[2].HeaderText = "Номер клиента";
            dataGridView1.Columns[3].HeaderText = "Имя";
            dataGridView1.Columns[4].HeaderText = "Общая сумма";
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        public void Update2()
        {
            int id = (int)dataGridView1.CurrentRow.Cells["id"].Value;
            String sql2 = "Select OrderInfo.id, OrderInfo.order_id, OrderInfo.product_id, Products.name, OrderInfo.quantity, OrderInfo.price from OrderInfo join Products on OrderInfo.product_id=Products.id where order_id=:id";
            NpgsqlDataAdapter da2 = new NpgsqlDataAdapter();
            da2.SelectCommand = new NpgsqlCommand(sql2, con);
            da2.SelectCommand.Parameters.AddWithValue("id", id);
            ds2.Reset();
            da2.Fill(ds2);
            dt2 = ds2.Tables[0];
            dataGridView2.DataSource = dt2;
            dataGridView2.Columns[0].HeaderText = "Номер";
            dataGridView2.Columns[1].HeaderText = "Номер заказа";
            dataGridView2.Columns[2].HeaderText = "Номер товара";
            dataGridView2.Columns[3].HeaderText = "Товар";
            dataGridView2.Columns[4].HeaderText = "Кол-во";
            dataGridView2.Columns[5].HeaderText = "Цена";
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void заказToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IOrders f = new IOrders(con);
            f.ShowDialog();
            Update1();
            Update2();
        }

        private void информациюОЗаказеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IOrderInfo f = new IOrderInfo(con);
            f.ShowDialog();
            Update2();
        }

        private void заказToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            int id = (int)dataGridView1.CurrentRow.Cells["id"].Value;
            NpgsqlCommand command = new NpgsqlCommand("Delete Orders where id = :id", con);
            command.Parameters.AddWithValue("id", id);
            command.ExecuteNonQuery();
            Update1();
            Update2();
        }

        private void информациюОЗаказеToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            int id = (int)dataGridView2.CurrentRow.Cells["id"].Value;
            NpgsqlCommand command = new NpgsqlCommand("Delete from OrderInfo where id = :id", con);
            command.Parameters.AddWithValue("id", id);
            command.ExecuteNonQuery();
            Update2();
        }

        private void заказToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            int id = (int)dataGridView1.CurrentRow.Cells["id"].Value;
            int indexRow = (int)dataGridView1.CurrentRow.Cells["client_id"].Value;
            UOrders f = new UOrders(con, id, indexRow);
            f.ShowDialog();
            Update1();
            Update2();
        }

        private void информациюОЗаказеToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            int id = (int)dataGridView2.CurrentRow.Cells["id"].Value;
            int indexRow1 = (int)dataGridView2.CurrentRow.Cells["order_id"].Value;
            int indexRow2 = (int)dataGridView2.CurrentRow.Cells["product_id"].Value;
            UOrderInfo f = new UOrderInfo(con, id, indexRow1, indexRow2);
            f.ShowDialog();
            Update2();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Update2();
        }
    }
}
