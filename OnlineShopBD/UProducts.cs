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
    public partial class UProducts : Form
    {
        public NpgsqlConnection con;
        int id;
        public UProducts(NpgsqlConnection con, int id)
        {
            InitializeComponent();
            this.con = con;
            this.id = id;

            NpgsqlCommand command = new NpgsqlCommand("SELECT * FROM Products where id=:id", con);
            command.Parameters.AddWithValue("id", id);
            var reader = command.ExecuteReader();
            reader.Read();
            textBox1.Text = reader.GetString(1);
            textBox2.Text = reader.GetInt32(2).ToString();
            reader.Close();
        }

        private void UProducts_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            NpgsqlCommand command = new NpgsqlCommand("UPDATE Orders SET name=:name, quantity=:quantity where id=:id", con);
            command.Parameters.AddWithValue("name", textBox1.Text);
            command.Parameters.AddWithValue("quantity", Int32.Parse(textBox2.Text));
            command.ExecuteNonQuery();
            Close();
        }
    }
}
