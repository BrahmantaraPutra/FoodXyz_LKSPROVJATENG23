namespace FoodXyz_LKSPROV23JABAR.Forms
{
    partial class GudangControl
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
            panel1 = new Panel();
            label3 = new Label();
            btn_logout = new Button();
            txt_username = new Label();
            label1 = new Label();
            panel_content = new Panel();
            label11 = new Label();
            dg_barang = new DataGridView();
            txt_search = new TextBox();
            label10 = new Label();
            groupBox1 = new GroupBox();
            btn_save = new Button();
            txt_namabarang = new TextBox();
            btn_add = new Button();
            btn_edit = new Button();
            btn_delete = new Button();
            num_jum = new NumericUpDown();
            date_ex = new DateTimePicker();
            cb_satuan = new ComboBox();
            txt_harga = new TextBox();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            txt_code = new TextBox();
            label4 = new Label();
            label2 = new Label();
            barangBindingSource = new BindingSource(components);
            panel1.SuspendLayout();
            panel_content.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dg_barang).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)num_jum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)barangBindingSource).BeginInit();
            SuspendLayout();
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
            panel1.TabIndex = 1;
            panel1.Paint += panel1_Paint;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(58, 201);
            label3.Name = "label3";
            label3.Size = new Size(91, 30);
            label3.TabIndex = 6;
            label3.Text = "Gudang";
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
            // panel_content
            // 
            panel_content.Controls.Add(label11);
            panel_content.Controls.Add(dg_barang);
            panel_content.Controls.Add(txt_search);
            panel_content.Controls.Add(label10);
            panel_content.Controls.Add(groupBox1);
            panel_content.Controls.Add(label2);
            panel_content.Location = new Point(218, 0);
            panel_content.Name = "panel_content";
            panel_content.Size = new Size(766, 661);
            panel_content.TabIndex = 2;
            panel_content.Paint += panel_content_Paint;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(27, 287);
            label11.Name = "label11";
            label11.Size = new Size(185, 37);
            label11.TabIndex = 8;
            label11.Text = "Stock Barang";
            // 
            // dg_barang
            // 
            dg_barang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dg_barang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dg_barang.Location = new Point(27, 330);
            dg_barang.Name = "dg_barang";
            dg_barang.Size = new Size(710, 276);
            dg_barang.TabIndex = 7;
            // 
            // txt_search
            // 
            txt_search.Location = new Point(504, 284);
            txt_search.Name = "txt_search";
            txt_search.Size = new Size(233, 23);
            txt_search.TabIndex = 6;
            txt_search.TextChanged += txt_search_TextChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(456, 287);
            label10.Name = "label10";
            label10.Size = new Size(42, 15);
            label10.TabIndex = 5;
            label10.Text = "Search";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btn_save);
            groupBox1.Controls.Add(txt_namabarang);
            groupBox1.Controls.Add(btn_add);
            groupBox1.Controls.Add(btn_edit);
            groupBox1.Controls.Add(btn_delete);
            groupBox1.Controls.Add(num_jum);
            groupBox1.Controls.Add(date_ex);
            groupBox1.Controls.Add(cb_satuan);
            groupBox1.Controls.Add(txt_harga);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txt_code);
            groupBox1.Controls.Add(label4);
            groupBox1.Location = new Point(27, 84);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(710, 185);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            // 
            // btn_save
            // 
            btn_save.Location = new Point(582, 138);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(99, 30);
            btn_save.TabIndex = 19;
            btn_save.Text = "Save";
            btn_save.UseVisualStyleBackColor = true;
            btn_save.Click += btn_save_Click;
            // 
            // txt_namabarang
            // 
            txt_namabarang.Location = new Point(109, 60);
            txt_namabarang.Name = "txt_namabarang";
            txt_namabarang.Size = new Size(218, 23);
            txt_namabarang.TabIndex = 18;
            // 
            // btn_add
            // 
            btn_add.Location = new Point(372, 138);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(99, 30);
            btn_add.TabIndex = 17;
            btn_add.Text = "Add";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.Click += btn_add_Click;
            // 
            // btn_edit
            // 
            btn_edit.Location = new Point(477, 138);
            btn_edit.Name = "btn_edit";
            btn_edit.Size = new Size(99, 30);
            btn_edit.TabIndex = 16;
            btn_edit.Text = "Edit";
            btn_edit.UseVisualStyleBackColor = true;
            btn_edit.Click += btn_edit_Click;
            // 
            // btn_delete
            // 
            btn_delete.Location = new Point(267, 138);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(99, 30);
            btn_delete.TabIndex = 15;
            btn_delete.Text = "Delete";
            btn_delete.UseVisualStyleBackColor = true;
            btn_delete.Click += btn_delete_Click;
            // 
            // num_jum
            // 
            num_jum.Location = new Point(463, 26);
            num_jum.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            num_jum.Name = "num_jum";
            num_jum.Size = new Size(218, 23);
            num_jum.TabIndex = 14;
            num_jum.TextAlign = HorizontalAlignment.Center;
            // 
            // date_ex
            // 
            date_ex.Location = new Point(109, 96);
            date_ex.Name = "date_ex";
            date_ex.Size = new Size(218, 23);
            date_ex.TabIndex = 13;
            // 
            // cb_satuan
            // 
            cb_satuan.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_satuan.FormattingEnabled = true;
            cb_satuan.Items.AddRange(new object[] { "tes", "angga" });
            cb_satuan.Location = new Point(463, 60);
            cb_satuan.Name = "cb_satuan";
            cb_satuan.Size = new Size(218, 23);
            cb_satuan.TabIndex = 12;
            // 
            // txt_harga
            // 
            txt_harga.Location = new Point(463, 96);
            txt_harga.Name = "txt_harga";
            txt_harga.Size = new Size(218, 23);
            txt_harga.TabIndex = 11;
            txt_harga.KeyPress += txt_harga_KeyPress;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(358, 99);
            label9.Name = "label9";
            label9.Size = new Size(94, 15);
            label9.TabIndex = 10;
            label9.Text = "Harga Persatuan";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(358, 63);
            label8.Name = "label8";
            label8.Size = new Size(43, 15);
            label8.TabIndex = 8;
            label8.Text = "Satuan";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(358, 29);
            label7.Name = "label7";
            label7.Size = new Size(85, 15);
            label7.TabIndex = 6;
            label7.Text = "Jumlah Barang";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(17, 99);
            label6.Name = "label6";
            label6.Size = new Size(72, 15);
            label6.TabIndex = 4;
            label6.Text = "Expired Data";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(17, 63);
            label5.Name = "label5";
            label5.Size = new Size(79, 15);
            label5.TabIndex = 2;
            label5.Text = "Nama Barang";
            // 
            // txt_code
            // 
            txt_code.Location = new Point(109, 26);
            txt_code.Name = "txt_code";
            txt_code.Size = new Size(218, 23);
            txt_code.TabIndex = 1;
            txt_code.TextChanged += txt_code_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(17, 29);
            label4.Name = "label4";
            label4.Size = new Size(74, 15);
            label4.TabIndex = 0;
            label4.Text = "Kode Barang";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(258, 25);
            label2.Name = "label2";
            label2.Size = new Size(249, 47);
            label2.TabIndex = 3;
            label2.Text = "Kelola Barang";
            // 
            // barangBindingSource
            // 
            barangBindingSource.DataSource = typeof(Models.Barang);
            // 
            // GudangControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel_content);
            Controls.Add(panel1);
            Name = "GudangControl";
            Size = new Size(984, 661);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel_content.ResumeLayout(false);
            panel_content.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dg_barang).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)num_jum).EndInit();
            ((System.ComponentModel.ISupportInitialize)barangBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btn_logout;
        private Label txt_username;
        private Label label1;
        private Panel panel_content;
        private Label label3;
        private GroupBox groupBox1;
        private TextBox textBox4;
        private Label label7;
        private TextBox textBox3;
        private Label label6;
        private TextBox textBox2;
        private Label label5;
        private TextBox txt_code;
        private Label label4;
        private Label label2;
        private Button btn_add;
        private Button btn_edit;
        private Button btn_delete;
        private NumericUpDown num_jum;
        private DateTimePicker date_ex;
        private ComboBox cb_satuan;
        private TextBox txt_harga;
        private Label label9;
        private Label label8;
        private TextBox txt_search;
        private Label label10;
        private DataGridView dg_barang;
        private BindingSource barangBindingSource;
        private TextBox txt_namabarang;
        private Label label11;
        private Button btn_save;
    }
}
