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
    public partial class VInvoices : Form
    {
        public NpgsqlConnection con;
        DataTable dt1 = new DataTable();
        DataTable dt2 = new DataTable();
        DataSet ds1 = new DataSet();
        DataSet ds2 = new DataSet();
        public VInvoices(NpgsqlConnection con)
        {
            InitializeComponent();
            this.con = con;
        }

        private void VInvoices_Load(object sender, EventArgs e)
        {
            Update1();
            Update2();
        }

        public void Update1()
        {
            String sql1 = "Select * from Invoices";
            NpgsqlDataAdapter da1 = new NpgsqlDataAdapter(sql1, con);
            ds1.Reset();
            da1.Fill(ds1);
            dt1 = ds1.Tables[0];
            dataGridView1.DataSource = dt1;
            dataGridView1.Columns[0].HeaderText = "Номер";
            dataGridView1.Columns[1].HeaderText = "Дата";
            dataGridView1.Columns[2].HeaderText = "Общая сумма";
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        public void Update2()
        {
            int id = (int)dataGridView1.CurrentRow.Cells["id"].Value;
            String sql2 = "Select InvoiceInfo.id, InvoiceInfo.invoice_id, InvoiceInfo.product_id, Products.name, InvoiceInfo.quantity, InvoiceInfo.price from InvoiceInfo join Products on InvoiceInfo.product_id=Products.id where invoice_id=:id";
            NpgsqlDataAdapter da2 = new NpgsqlDataAdapter();
            da2.SelectCommand = new NpgsqlCommand(sql2, con);
            da2.SelectCommand.Parameters.AddWithValue("id", id);
            ds2.Reset();
            da2.Fill(ds2);
            dt2 = ds2.Tables[0];
            dataGridView2.DataSource = dt2;
            dataGridView2.Columns[0].HeaderText = "Номер";
            dataGridView2.Columns[1].HeaderText = "Номер накладной";
            dataGridView2.Columns[2].HeaderText = "Номер товара";
            dataGridView2.Columns[3].HeaderText = "Товар";
            dataGridView2.Columns[4].HeaderText = "Кол-во";
            dataGridView2.Columns[5].HeaderText = "Цена";
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void накладнуюToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IInvoices f = new IInvoices(con);
            f.ShowDialog();
            Update1();
            Update2();
        }

        private void информациюОбНакладнойToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IInvoiceInfo f = new IInvoiceInfo(con);
            f.ShowDialog();
            Update2();
        }

        private void накладнуюToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            int id = (int)dataGridView1.CurrentRow.Cells["id"].Value;
            NpgsqlCommand command = new NpgsqlCommand("Delete Invoices where id = :id", con);
            command.Parameters.AddWithValue("id", id);
            command.ExecuteNonQuery();
            Update1();
            Update2();
        }

        private void информациюОбНакладнойToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            int id = (int)dataGridView2.CurrentRow.Cells["id"].Value;
            NpgsqlCommand command = new NpgsqlCommand("Delete from InvoiceInfo where id = :id", con);
            command.Parameters.AddWithValue("id", id);
            command.ExecuteNonQuery();
            Update2();
        }

        private void накладнуюToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            int id = (int)dataGridView1.CurrentRow.Cells["id"].Value;
            UInvoices f = new UInvoices(con, id);
            f.ShowDialog();
            Update1();
            Update2();
        }

        private void информациюОбНакладнойToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            int id = (int)dataGridView2.CurrentRow.Cells["id"].Value;
            int indexRow1 = (int)dataGridView2.CurrentRow.Cells["invoice_id"].Value;
            int indexRow2 = (int)dataGridView2.CurrentRow.Cells["product_id"].Value;
            UInvoiceInfo f = new UInvoiceInfo(con, id, indexRow1, indexRow2);
            f.ShowDialog();
            Update2();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Update2();
        }
    }
}
