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
    public partial class UInvoices : Form
    {
        public NpgsqlConnection con;
        int id;
        public UInvoices(NpgsqlConnection con, int id)
        {
            InitializeComponent();
            this.con = con;
            this.id = id;

            NpgsqlCommand command = new NpgsqlCommand("SELECT * FROM Invoices where id=:id", con);
            command.Parameters.AddWithValue("id", id);
            var reader = command.ExecuteReader();
            reader.Read();
            dateTimePicker1.Value = reader.GetDateTime(1);
            reader.Close();
        }

        private void UInvoices_Load(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            NpgsqlCommand command = new NpgsqlCommand("UPDATE Orders SET date=:date where id=:id", con);
            command.Parameters.AddWithValue("id", id);
            command.Parameters.AddWithValue("date", dateTimePicker1.Value);
            command.ExecuteNonQuery();
            Close();
        }
    }
}
