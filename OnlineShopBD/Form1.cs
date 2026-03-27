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
    public partial class Form1 : Form
    {
        public NpgsqlConnection con;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            con = new NpgsqlConnection("Server=localhost;Port=5432;UserID=postgres;Password=123;Database=OnlineShop");
            con.Open();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            VClients f = new VClients(con);
            f.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            VProducts f = new VProducts(con);
            f.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            VOrders f = new VOrders(con);
            f.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            VOrderInfo f = new VOrderInfo(con);
            f.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            VInvoices f = new VInvoices(con);
            f.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            VInvoiceInfo f = new VInvoiceInfo(con);
            f.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            // Создание объекта Workbook
            Workbook wb = new Workbook();
            Worksheet ws = wb.Worksheets[0];

            // Создание объекта DataTable и DataSet
            DataTable dt = new DataTable();
            DataSet ds = new DataSet();

            DataTable dt1 = new DataTable();
            DataSet ds1 = new DataSet();
            String sql1 = "Select * from Invoices";
            NpgsqlDataAdapter da1 = new NpgsqlDataAdapter(sql1, con);
            ds1.Reset();
            da1.Fill(ds1);
            dt1 = ds1.Tables[0];

            for (int i = 0; i < dt1.Rows.Count; i++)
            {
                //Получение первой рабочей страницы
                ws = wb.Worksheets[i];
                //Создание одномерного массива
                string[] one1 = new string[] { "Дата", "Общая сумма"};
                string[] two1 = new string[] { dt1.Rows[i].ItemArray[1].ToString(), dt1.Rows[i].ItemArray[2].ToString()};

                //Запись массива в первую строку таблицы
                ws.InsertArray(one1, 1, 1, false);
                ws.InsertArray(two1, 2, 1, false);

                string[] one2 = new string[] { "Товар", "Кол-во", "Цена", "Сумма" };
          
                //Запись массива в таблицу, начиная с ячейки A3
                ws.InsertArray(one2, 4, 1, false);


                String sql = "Select Products.name, InvoiceInfo.quantity, InvoiceInfo.price from InvoiceInfo join Products on InvoiceInfo.product_id=Products.id";
                NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, con);
                ds.Reset();
                da.Fill(ds);
                dt = ds.Tables[0];

                dt.Columns.Add("sum", typeof(Int32));

                string[,] two2 = new string[dt.Rows.Count, dt.Columns.Count];

                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    int sum = Int32.Parse(dt.Rows[j].ItemArray[1].ToString()) * Int32.Parse(dt.Rows[j].ItemArray[2].ToString());
                    dt.Rows[j]["sum"] = sum.ToString();

                    for (int k = 0; k < dt.Columns.Count; k++)
                        two2[j, k] = dt.Rows[j].ItemArray[k].ToString();
                }

                //Запись массива в таблицу, начиная с ячейки A3
                ws.InsertArray(two2, 5, 1, false);
            }

            // Автоматическая подгонка ширины столбцов
            ws.AllocatedRange.AutoFitColumns();

            // Созранение в файл Excel
            wb.SaveToFile("Задание1.xlsx", ExcelVersion.Version2016);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Num2 f = new Num2(con);
            f.ShowDialog();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Num3 f = new Num3(con);
            f.ShowDialog();
        }
    }
}
