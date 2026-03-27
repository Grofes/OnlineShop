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
    public partial class IClients : Form
    {
        public NpgsqlConnection con;
        public IClients(NpgsqlConnection con)
        {
            InitializeComponent();
            this.con = con;
        }

        private void IClients_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            NpgsqlCommand command = new NpgsqlCommand("INSERT INTO Clients(name, address, phone) VALUES (:name, :address, :phone)", con);
            command.Parameters.AddWithValue("name", textBox1.Text);
            command.Parameters.AddWithValue("address", textBox2.Text);
            command.Parameters.AddWithValue("phone", textBox3.Text);
            command.ExecuteNonQuery();
            Close();
        }
    }
}
