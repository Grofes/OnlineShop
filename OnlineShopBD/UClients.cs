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
    public partial class UClients : Form
    {
        public NpgsqlConnection con;
        int id;
        public UClients(NpgsqlConnection con, int id)
        {
            InitializeComponent();
            this.con = con;
            this.id = id;

            NpgsqlCommand command = new NpgsqlCommand("SELECT * FROM Clients where id=:id", con);
            command.Parameters.AddWithValue("id", id);
            var reader = command.ExecuteReader();
            reader.Read();
            textBox1.Text = reader.GetString(1);
            textBox2.Text = reader.GetString(2);
            textBox3.Text = reader.GetString(3);
            reader.Close();
        }

        private void UClients_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            NpgsqlCommand command = new NpgsqlCommand("UPDATE Clients SET name=:name, address=:address, phone=:phone where id=:id", con);
            command.Parameters.AddWithValue("id", id);
            command.Parameters.AddWithValue("name", textBox1.Text);
            command.Parameters.AddWithValue("address", textBox2.Text);
            command.Parameters.AddWithValue("phone", textBox3.Text);
            command.ExecuteNonQuery();
            Close();
        }
    }
}
