namespace FoodXyz_LKSPROV23JABAR.Forms
{
    partial class KasirControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            barangBindingSource = new BindingSource(components);
            label2 = new Label();
            panel_content = new Panel();
            btn_simpan = new Button();
            btn_print = new Button();
            txt_nominalkembalian = new Label();
            label11 = new Label();
            btn_bayar = new Button();
            txt_suptotal = new TextBox();
            txt_nominaltotal = new Label();
            label9 = new Label();
            dg_keranjang = new DataGridView();
            label8 = new Label();
            groupBox1 = new GroupBox();
            btn_reset = new Button();
            btn_add = new Button();
            txt_total = new TextBox();
            label7 = new Label();
            txt_jumlah = new NumericUpDown();
            label6 = new Label();
            txt_satuan = new TextBox();
            label5 = new Label();
            txt_menu = new ComboBox();
            label4 = new Label();
            label3 = new Label();
            btn_logout = new Button();
            txt_username = new Label();
            label1 = new Label();
            panel1 = new Panel();
            barangBindingSource1 = new BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)barangBindingSource).BeginInit();
            panel_content.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dg_keranjang).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txt_jumlah).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)barangBindingSource1).BeginInit();
            SuspendLayout();
            // 
            // barangBindingSource
            // 
            barangBindingSource.DataSource = typeof(Models.Barang);
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(243, 25);
            label2.Name = "label2";
            label2.Size = new Size(283, 47);
            label2.TabIndex = 3;
            label2.Text = "Kelola Transaksi";
            // 
            // panel_content
            // 
            panel_content.Controls.Add(btn_simpan);
            panel_content.Controls.Add(btn_print);
            panel_content.Controls.Add(txt_nominalkembalian);
            panel_content.Controls.Add(label11);
            panel_content.Controls.Add(btn_bayar);
            panel_content.Controls.Add(txt_suptotal);
            panel_content.Controls.Add(txt_nominaltotal);
            panel_content.Controls.Add(label9);
            panel_content.Controls.Add(dg_keranjang);
            panel_content.Controls.Add(label8);
            panel_content.Controls.Add(groupBox1);
            panel_content.Controls.Add(label2);
            panel_content.Location = new Point(208, 0);
            panel_content.Name = "panel_content";
            panel_content.Size = new Size(776, 661);
            panel_content.TabIndex = 4;
            panel_content.Paint += panel_content_Paint;
            // 
            // btn_simpan
            // 
            btn_simpan.BackColor = SystemColors.ActiveCaption;
            btn_simpan.Location = new Point(612, 544);
            btn_simpan.Name = "btn_simpan";
            btn_simpan.Size = new Size(124, 33);
            btn_simpan.TabIndex = 14;
            btn_simpan.Text = "Simpan";
            btn_simpan.UseVisualStyleBackColor = false;
            btn_simpan.Click += btn_simpan_Click;
            // 
            // btn_print
            // 
            btn_print.BackColor = SystemColors.ActiveCaption;
            btn_print.Location = new Point(482, 544);
            btn_print.Name = "btn_print";
            btn_print.Size = new Size(124, 33);
            btn_print.TabIndex = 13;
            btn_print.Text = "Print";
            btn_print.UseVisualStyleBackColor = false;
            btn_print.Click += btn_print_Click;
            // 
            // txt_nominalkembalian
            // 
            txt_nominalkembalian.AutoSize = true;
            txt_nominalkembalian.Location = new Point(100, 589);
            txt_nominalkembalian.Name = "txt_nominalkembalian";
            txt_nominalkembalian.Size = new Size(33, 15);
            txt_nominalkembalian.TabIndex = 12;
            txt_nominalkembalian.Text = "Rp. 0";
            txt_nominalkembalian.Click += txt_nominalkembalian_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(26, 589);
            label11.Name = "label11";
            label11.Size = new Size(63, 15);
            label11.TabIndex = 11;
            label11.Text = "Kembalian";
            // 
            // btn_bayar
            // 
            btn_bayar.BackColor = SystemColors.ActiveCaption;
            btn_bayar.Location = new Point(26, 544);
            btn_bayar.Name = "btn_bayar";
            btn_bayar.Size = new Size(174, 33);
            btn_bayar.TabIndex = 10;
            btn_bayar.Text = "Bayar";
            btn_bayar.UseVisualStyleBackColor = false;
            btn_bayar.Click += btn_bayar_Click;
            // 
            // txt_suptotal
            // 
            txt_suptotal.Location = new Point(26, 515);
            txt_suptotal.Name = "txt_suptotal";
            txt_suptotal.Size = new Size(174, 23);
            txt_suptotal.TabIndex = 9;
            txt_suptotal.TextChanged += txt_suptotal_TextChanged;
            // 
            // txt_nominaltotal
            // 
            txt_nominaltotal.AutoSize = true;
            txt_nominaltotal.Location = new Point(100, 497);
            txt_nominaltotal.Name = "txt_nominaltotal";
            txt_nominaltotal.Size = new Size(66, 15);
            txt_nominaltotal.TabIndex = 8;
            txt_nominaltotal.Text = "Rp. 200.000";
            txt_nominaltotal.Click += txt_nominaltotal_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(26, 497);
            label9.Name = "label9";
            label9.Size = new Size(68, 15);
            label9.TabIndex = 7;
            label9.Text = "Total Harga";
            // 
            // dg_keranjang
            // 
            dg_keranjang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dg_keranjang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dg_keranjang.Location = new Point(26, 300);
            dg_keranjang.Name = "dg_keranjang";
            dg_keranjang.Size = new Size(710, 185);
            dg_keranjang.TabIndex = 6;
            dg_keranjang.CellContentClick += dg_keranjang_CellContentClick;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(26, 272);
            label8.Name = "label8";
            label8.Size = new Size(103, 25);
            label8.TabIndex = 5;
            label8.Text = "Keranjang";
            label8.Click += label8_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btn_reset);
            groupBox1.Controls.Add(btn_add);
            groupBox1.Controls.Add(txt_total);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(txt_jumlah);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(txt_satuan);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txt_menu);
            groupBox1.Controls.Add(label4);
            groupBox1.Location = new Point(26, 89);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(710, 169);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            // 
            // btn_reset
            // 
            btn_reset.Location = new Point(582, 109);
            btn_reset.Name = "btn_reset";
            btn_reset.Size = new Size(106, 34);
            btn_reset.TabIndex = 9;
            btn_reset.Text = "Reset";
            btn_reset.UseVisualStyleBackColor = true;
            btn_reset.Click += btn_reset_Click;
            // 
            // btn_add
            // 
            btn_add.Location = new Point(470, 109);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(106, 34);
            btn_add.TabIndex = 8;
            btn_add.Text = "Add";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.Click += btn_add_Click;
            // 
            // txt_total
            // 
            txt_total.Location = new Point(480, 64);
            txt_total.Name = "txt_total";
            txt_total.ReadOnly = true;
            txt_total.Size = new Size(208, 23);
            txt_total.TabIndex = 7;
            txt_total.TextChanged += txt_total_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(392, 67);
            label7.Name = "label7";
            label7.Size = new Size(68, 15);
            label7.TabIndex = 6;
            label7.Text = "Total Harga";
            // 
            // txt_jumlah
            // 
            txt_jumlah.Location = new Point(480, 26);
            txt_jumlah.Name = "txt_jumlah";
            txt_jumlah.Size = new Size(208, 23);
            txt_jumlah.TabIndex = 5;
            txt_jumlah.TextAlign = HorizontalAlignment.Center;
            txt_jumlah.ValueChanged += txt_jumlah_ValueChanged_1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(392, 29);
            label6.Name = "label6";
            label6.Size = new Size(58, 15);
            label6.TabIndex = 4;
            label6.Text = "Quantitas";
            // 
            // txt_satuan
            // 
            txt_satuan.Location = new Point(103, 64);
            txt_satuan.Name = "txt_satuan";
            txt_satuan.ReadOnly = true;
            txt_satuan.Size = new Size(208, 23);
            txt_satuan.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(19, 67);
            label5.Name = "label5";
            label5.Size = new Size(78, 15);
            label5.TabIndex = 2;
            label5.Text = "Harga Satuan";
            // 
            // txt_menu
            // 
            txt_menu.DropDownStyle = ComboBoxStyle.DropDownList;
            txt_menu.FormattingEnabled = true;
            txt_menu.Location = new Point(103, 26);
            txt_menu.Name = "txt_menu";
            txt_menu.Size = new Size(208, 23);
            txt_menu.TabIndex = 1;
            txt_menu.SelectedIndexChanged += txt_menu_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(19, 29);
            label4.Name = "label4";
            label4.Size = new Size(64, 15);
            label4.TabIndex = 0;
            label4.Text = "Pilih Menu";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(76, 202);
            label3.Name = "label3";
            label3.Size = new Size(61, 30);
            label3.TabIndex = 6;
            label3.Text = "Kasir";
            // 
            // btn_logout
            // 
            btn_logout.Location = new Point(12, 244);
            btn_logout.Name = "btn_logout";
            btn_logout.Size = new Size(190, 36);
            btn_logout.TabIndex = 5;
            btn_logout.Text = "Logout";
            btn_logout.UseVisualStyleBackColor = true;
            btn_logout.Click += btn_logout_Click;
            // 
            // txt_username
            // 
            txt_username.AutoSize = true;
            txt_username.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txt_username.Location = new Point(12, 25);
            txt_username.Name = "txt_username";
            txt_username.Size = new Size(110, 30);
            txt_username.TabIndex = 1;
            txt_username.Text = "Username";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 10);
            label1.Name = "label1";
            label1.Size = new Size(57, 15);
            label1.TabIndex = 0;
            label1.Text = "Welcome";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(label3);
            panel1.Controls.Add(btn_logout);
            panel1.Controls.Add(txt_username);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(218, 661);
            panel1.TabIndex = 3;
            panel1.Paint += panel1_Paint;
            // 
            // barangBindingSource1
            // 
            barangBindingSource1.DataSource = typeof(Models.Barang);
            // 
            // KasirControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel_content);
            Controls.Add(panel1);
            Name = "KasirControl";
            Size = new Size(984, 661);
            Load += KasirControl_Load_1;
            ((System.ComponentModel.ISupportInitialize)barangBindingSource).EndInit();
            panel_content.ResumeLayout(false);
            panel_content.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dg_keranjang).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txt_jumlah).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)barangBindingSource1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private BindingSource barangBindingSource;
        private Label label2;
        private Panel panel_content;
        private Label label3;
        private Button btn_logout;
        private Label txt_username;
        private Label label1;
        private Panel panel1;
        private GroupBox groupBox1;
        private Label label7;
        private NumericUpDown txt_jumlah;
        private Label label6;
        private TextBox txt_satuan;
        private Label label5;
        private ComboBox txt_menu;
        private Label label4;
        private Label label8;
        private Button btn_reset;
        private Button btn_add;
        private TextBox txt_total;
        private Button btn_simpan;
        private Button btn_print;
        private Label txt_nominalkembalian;
        private Label label11;
        private Button btn_bayar;
        private TextBox txt_suptotal;
        private Label txt_nominaltotal;
        private Label label9;
        private DataGridView dg_keranjang;
        private BindingSource barangBindingSource1;
    }
}
