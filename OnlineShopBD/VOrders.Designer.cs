
namespace OnlineShopBD
{
    partial class VOrders
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.добавитьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.удалитьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.изменитьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.заказToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.заказToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.заказToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.информациюОЗаказеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.информациюОЗаказеToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.информациюОЗаказеToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(35, 52);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(725, 160);
            this.dataGridView1.TabIndex = 6;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.добавитьToolStripMenuItem,
            this.удалитьToolStripMenuItem,
            this.изменитьToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 5;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // добавитьToolStripMenuItem
            // 
            this.добавитьToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.заказToolStripMenuItem,
            this.информациюОЗаказеToolStripMenuItem});
            this.добавитьToolStripMenuItem.Name = "добавитьToolStripMenuItem";
            this.добавитьToolStripMenuItem.Size = new System.Drawing.Size(71, 20);
            this.добавитьToolStripMenuItem.Text = "Добавить";
            // 
            // удалитьToolStripMenuItem
            // 
            this.удалитьToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.заказToolStripMenuItem1,
            this.информациюОЗаказеToolStripMenuItem1});
            this.удалитьToolStripMenuItem.Name = "удалитьToolStripMenuItem";
            this.удалитьToolStripMenuItem.Size = new System.Drawing.Size(63, 20);
            this.удалитьToolStripMenuItem.Text = "Удалить";
            // 
            // изменитьToolStripMenuItem
            // 
            this.изменитьToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.заказToolStripMenuItem2,
            this.информациюОЗаказеToolStripMenuItem2});
            this.изменитьToolStripMenuItem.Name = "изменитьToolStripMenuItem";
            this.изменитьToolStripMenuItem.Size = new System.Drawing.Size(73, 20);
            this.изменитьToolStripMenuItem.Text = "Изменить";
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(35, 256);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.Size = new System.Drawing.Size(725, 160);
            this.dataGridView2.TabIndex = 7;
            // 
            // заказToolStripMenuItem
            // 
            this.заказToolStripMenuItem.Name = "заказToolStripMenuItem";
            this.заказToolStripMenuItem.Size = new System.Drawing.Size(199, 22);
            this.заказToolStripMenuItem.Text = "Заказ";
            this.заказToolStripMenuItem.Click += new System.EventHandler(this.заказToolStripMenuItem_Click);
            // 
            // заказToolStripMenuItem1
            // 
            this.заказToolStripMenuItem1.Name = "заказToolStripMenuItem1";
            this.заказToolStripMenuItem1.Size = new System.Drawing.Size(199, 22);
            this.заказToolStripMenuItem1.Text = "Заказ";
            this.заказToolStripMenuItem1.Click += new System.EventHandler(this.заказToolStripMenuItem1_Click);
            // 
            // заказToolStripMenuItem2
            // 
            this.заказToolStripMenuItem2.Name = "заказToolStripMenuItem2";
            this.заказToolStripMenuItem2.Size = new System.Drawing.Size(199, 22);
            this.заказToolStripMenuItem2.Text = "Заказ";
            this.заказToolStripMenuItem2.Click += new System.EventHandler(this.заказToolStripMenuItem2_Click);
            // 
            // информациюОЗаказеToolStripMenuItem
            // 
            this.информациюОЗаказеToolStripMenuItem.Name = "информациюОЗаказеToolStripMenuItem";
            this.информациюОЗаказеToolStripMenuItem.Size = new System.Drawing.Size(199, 22);
            this.информациюОЗаказеToolStripMenuItem.Text = "Информацию о заказе";
            this.информациюОЗаказеToolStripMenuItem.Click += new System.EventHandler(this.информациюОЗаказеToolStripMenuItem_Click);
            // 
            // информациюОЗаказеToolStripMenuItem1
            // 
            this.информациюОЗаказеToolStripMenuItem1.Name = "информациюОЗаказеToolStripMenuItem1";
            this.информациюОЗаказеToolStripMenuItem1.Size = new System.Drawing.Size(199, 22);
            this.информациюОЗаказеToolStripMenuItem1.Text = "Информацию о заказе";
            this.информациюОЗаказеToolStripMenuItem1.Click += new System.EventHandler(this.информациюОЗаказеToolStripMenuItem1_Click);
            // 
            // информациюОЗаказеToolStripMenuItem2
            // 
            this.информациюОЗаказеToolStripMenuItem2.Name = "информациюОЗаказеToolStripMenuItem2";
            this.информациюОЗаказеToolStripMenuItem2.Size = new System.Drawing.Size(199, 22);
            this.информациюОЗаказеToolStripMenuItem2.Text = "Информацию о заказе";
            this.информациюОЗаказеToolStripMenuItem2.Click += new System.EventHandler(this.информациюОЗаказеToolStripMenuItem2_Click);
            // 
            // VOrders
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.menuStrip1);
            this.Name = "VOrders";
            this.Text = "Заказы";
            this.Load += new System.EventHandler(this.VOrders_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem добавитьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem заказToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem информациюОЗаказеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem удалитьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem заказToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem информациюОЗаказеToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem изменитьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem заказToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem информациюОЗаказеToolStripMenuItem2;
        private System.Windows.Forms.DataGridView dataGridView2;
    }
}