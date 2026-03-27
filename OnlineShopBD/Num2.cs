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
    public partial class Num2 : Form
    {
        public NpgsqlConnection con;
        DataTable dt = new DataTable();
        DataSet ds = new DataSet();
        public Num2(NpgsqlConnection con)
        {
            InitializeComponent();
            this.con = con;
        }

        private void Num2_Load(object sender, EventArgs e)
        {
            String sql = "Select id, name from Clients";
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, con);
            ds.Reset();
            da.Fill(ds);
            dt = ds.Tables[0];

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                checkedListBox1.Items.Add(dt.Rows[i].ItemArray[1]);
            }

            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Получение id выбранных клиентов
            int[] idCl = new int[checkedListBox1.CheckedItems.Count];
            int k = 0;
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                if (checkedListBox1.GetItemChecked(i))
                {
                    idCl[k] = Int32.Parse(dt.Rows[i].ItemArray[0].ToString());
                    k++;
                }
            }

            // Получение заказов по дате
            DataTable dt1 = new DataTable();
            DataSet ds1 = new DataSet();

            String sql1 = "Select Orders.client_id, Products.name, OrderInfo.quantity from OrderInfo join Orders on OrderInfo.order_id=Orders.id join Products on OrderInfo.product_id=Products.id where Orders.date=:date";
            NpgsqlDataAdapter da1 = new NpgsqlDataAdapter();
            da1.SelectCommand = new NpgsqlCommand(sql1, con);
            da1.SelectCommand.Parameters.AddWithValue("date", dateTimePicker1.Value.Date);
            ds1.Reset();
            da1.Fill(ds1);
            dt1 = ds1.Tables[0];

            // Удаление не нужных клиентов из таблицы
            bool del;
            for (int i = 0; i < dt1.Rows.Count; i++)
            {
                del = true;
                for (int j = 0; j < idCl.Length; j++)
                {
                    if (dt1.Rows[i].ItemArray[0].ToString() == idCl[j].ToString())
                    {
                        del = false;
                        break;
                    }

                }

                if (del)
                {
                    dt1.Rows[i].Delete();
                    dt1.AcceptChanges();

                    i--;
                }
            }

            // Удаление столбца с id клиентов
            dt1.Columns.RemoveAt(0);

            // Сумма кол-ва одинаковых товаров
            for (int i = 0; i < dt1.Rows.Count - 1; i++)
            {
                for (int j = i + 1; j < dt1.Rows.Count; j++)
                {
                    if (dt1.Rows[i].ItemArray[0].ToString() == dt1.Rows[j].ItemArray[0].ToString())
                    {
                        int count = Int32.Parse(dt1.Rows[i].ItemArray[1].ToString()) + Int32.Parse(dt1.Rows[j].ItemArray[1].ToString());
                        dt1.Rows[i]["quantity"] = count.ToString();

                        dt1.Rows[j].Delete();
                        dt1.AcceptChanges();
                        j--;
                    }
                }
            }

            // Получение товаров и кол-во со склада
            DataTable dt2 = new DataTable();
            DataSet ds2 = new DataSet();

            String sql2 = "Select Products.name, InvoiceInfo.quantity from InvoiceInfo join Products on InvoiceInfo.product_id=Products.id";
            NpgsqlDataAdapter da2 = new NpgsqlDataAdapter(sql2, con);
            ds2.Reset();
            da2.Fill(ds2);
            dt2 = ds2.Tables[0];

            // Удаление не нужных товаров из таблицы
            for (int i = 0; i < dt2.Rows.Count; i++)
            {
                del = true;
                for (int j = 0; j < dt1.Rows.Count; j++)
                {
                    if (dt2.Rows[i].ItemArray[0].ToString() == dt1.Rows[j].ItemArray[0].ToString())
                    {
                        del = false;
                        break;
                    }

                }

                if (del)
                {
                    dt2.Rows[i].Delete();
                    dt2.AcceptChanges();

                    i--;
                }
            }

            // Разница между товарами на складе и в заказах
            for (int i = 0; i < dt2.Rows.Count; i++)
            {
                for (int j = 0; j < dt1.Rows.Count; j++)
                {
                    if (dt2.Rows[i].ItemArray[0].ToString() == dt1.Rows[j].ItemArray[0].ToString())
                    {
                        int count = Int32.Parse(dt1.Rows[j].ItemArray[1].ToString()) - Int32.Parse(dt2.Rows[i].ItemArray[1].ToString());

                        if (count <= 0)
                        {
                            dt1.Rows[j].Delete();
                            dt1.AcceptChanges();
                            j--;
                        }
                        else
                            dt1.Rows[j]["quantity"] = count.ToString();
                    }
                }
            }

            // Создание объекта Workbook
            Workbook wb = new Workbook();

            // Получение первой рабочей страницы
            Worksheet ws = wb.Worksheets[0];

            // Запись DataTable в таблицу
            ws.InsertDataTable(dt1, true, 1, 1, true);

            string[] one = new string[] { "Товар", "Кол-во" };
            ws.InsertArray(one, 1, 1, false);

            // Автоматическая подгонка ширины столбцов
            ws.AllocatedRange.AutoFitColumns();

            // Созранение в файл Excel
            wb.SaveToFile("Задание2.xlsx", ExcelVersion.Version2016);

            String sql = "Select id, name from Clients";
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, con);
            ds.Reset();
            da.Fill(ds);
            dt = ds.Tables[0];
        }
    }
}
