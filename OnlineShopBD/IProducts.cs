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
    public partial class IProducts : Form
    {
        public NpgsqlConnection con;
        public IProducts(NpgsqlConnection con)
        {
            InitializeComponent();
            this.con = con;
        }

        private void IProducts_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            NpgsqlCommand command = new NpgsqlCommand("INSERT INTO Products(name, quantity) VALUES (:name, :quantity)", con);
            command.Parameters.AddWithValue("name", textBox1.Text);
            command.Parameters.AddWithValue("quantity", Int32.Parse(textBox2.Text));
            command.ExecuteNonQuery();
            Close();
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {

        }
    }
}
