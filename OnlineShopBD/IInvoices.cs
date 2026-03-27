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
    public partial class IInvoices : Form
    {
        public NpgsqlConnection con;
        public IInvoices(NpgsqlConnection con)
        {
            InitializeComponent();
            this.con = con;
        }

        private void IInvoices_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            NpgsqlCommand command = new NpgsqlCommand("INSERT INTO Orders(date) VALUES (:date)", con);
            command.Parameters.AddWithValue("date", dateTimePicker1.Value);
            command.ExecuteNonQuery();
            Close();
        }
    }
}
