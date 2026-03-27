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
    public partial class VOrderInfo : Form
    {
        public NpgsqlConnection con;
        DataTable dt = new DataTable();
        DataSet ds = new DataSet();
        public VOrderInfo(NpgsqlConnection con)
        {
            InitializeComponent();
            this.con = con;
        }

        private void VOrderInfo_Load(object sender, EventArgs e)
        {
            Update();
        }

        public void Update()
        {
            String sql = "Select OrderInfo.id, OrderInfo.order_id, OrderInfo.product_id, Products.name, OrderInfo.quantity, OrderInfo.price from OrderInfo join Products on OrderInfo.product_id=Products.id";
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, con);
            ds.Reset();
            da.Fill(ds);
            dt = ds.Tables[0];
            dataGridView1.DataSource = dt;
            dataGridView1.Columns[0].HeaderText = "Номер";
            dataGridView1.Columns[1].HeaderText = "Номер заказа";
            dataGridView1.Columns[2].HeaderText = "Номер товара";
            dataGridView1.Columns[3].HeaderText = "Товар";
            dataGridView1.Columns[4].HeaderText = "Кол-во";
            dataGridView1.Columns[5].HeaderText = "Цена";
            dataGridView1.Columns[6].HeaderText = "Сумма";
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void добавитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IOrderInfo f = new IOrderInfo(con);
            f.ShowDialog();
            Update();
        }

        private void удалитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = (int)dataGridView1.CurrentRow.Cells["id"].Value;
            NpgsqlCommand command = new NpgsqlCommand("Delete from OrderInfo where id = :id", con);
            command.Parameters.AddWithValue("id", id);
            command.ExecuteNonQuery();
            Update();
        }

        private void изменитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = (int)dataGridView1.CurrentRow.Cells["id"].Value;
            int indexRow1 = (int)dataGridView1.CurrentRow.Cells["order_id"].Value;
            int indexRow2 = (int)dataGridView1.CurrentRow.Cells["product_id"].Value;
            UOrderInfo f = new UOrderInfo(con, id, indexRow1, indexRow2);
            f.ShowDialog();
            Update();
        }
    }
}
