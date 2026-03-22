namespace FoodXyz_LKSPROV23JABAR.Forms.AdminUI
{
    partial class KelolaUser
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
            label1 = new Label();
            groupBox2 = new GroupBox();
            btn_edit = new Button();
            btn_delete = new Button();
            btn_add = new Button();
            btn_save = new Button();
            edit_pw = new TextBox();
            label8 = new Label();
            edit_username = new TextBox();
            label9 = new Label();
            edit_alamat = new TextBox();
            label10 = new Label();
            edit_phone = new TextBox();
            label11 = new Label();
            edit_name = new TextBox();
            label12 = new Label();
            edit_type = new ComboBox();
            label13 = new Label();
            dg_user = new DataGridView();
            txt_seach = new TextBox();
            label14 = new Label();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dg_user).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(270, 29);
            label1.Name = "label1";
            label1.Size = new Size(205, 47);
            label1.TabIndex = 1;
            label1.Text = "Kelola User";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btn_edit);
            groupBox2.Controls.Add(btn_delete);
            groupBox2.Controls.Add(btn_add);
            groupBox2.Controls.Add(btn_save);
            groupBox2.Controls.Add(edit_pw);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(edit_username);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(edit_alamat);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(edit_phone);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(edit_name);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(edit_type);
            groupBox2.Controls.Add(label13);
            groupBox2.Location = new Point(19, 92);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(721, 262);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Form Edit User";
            // 
            // btn_edit
            // 
            btn_edit.Location = new Point(505, 218);
            btn_edit.Name = "btn_edit";
            btn_edit.Size = new Size(89, 28);
            btn_edit.TabIndex = 17;
            btn_edit.Text = "Edit";
            btn_edit.UseVisualStyleBackColor = true;
            btn_edit.Click += btn_edit_Click_1;
            // 
            // btn_delete
            // 
            btn_delete.Location = new Point(315, 218);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(89, 28);
            btn_delete.TabIndex = 16;
            btn_delete.Text = "Delete";
            btn_delete.UseVisualStyleBackColor = true;
            btn_delete.Click += btn_delete_Click;
            // 
            // btn_add
            // 
            btn_add.Location = new Point(410, 218);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(89, 28);
            btn_add.TabIndex = 15;
            btn_add.Text = "Add";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.Click += btn_add_Click;
            // 
            // btn_save
            // 
            btn_save.Location = new Point(600, 218);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(89, 28);
            btn_save.TabIndex = 12;
            btn_save.Text = "Save";
            btn_save.UseVisualStyleBackColor = true;
            btn_save.Click += btn_save_Click;
            // 
            // edit_pw
            // 
            edit_pw.Location = new Point(102, 174);
            edit_pw.Name = "edit_pw";
            edit_pw.Size = new Size(587, 23);
            edit_pw.TabIndex = 11;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(16, 177);
            label8.Name = "label8";
            label8.Size = new Size(57, 15);
            label8.TabIndex = 10;
            label8.Text = "Password";
            // 
            // edit_username
            // 
            edit_username.Location = new Point(102, 143);
            edit_username.Name = "edit_username";
            edit_username.Size = new Size(587, 23);
            edit_username.TabIndex = 9;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(16, 146);
            label9.Name = "label9";
            label9.Size = new Size(60, 15);
            label9.TabIndex = 8;
            label9.Text = "Username";
            // 
            // edit_alamat
            // 
            edit_alamat.Location = new Point(102, 114);
            edit_alamat.Name = "edit_alamat";
            edit_alamat.Size = new Size(587, 23);
            edit_alamat.TabIndex = 7;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(16, 117);
            label10.Name = "label10";
            label10.Size = new Size(45, 15);
            label10.TabIndex = 6;
            label10.Text = "Alamat";
            // 
            // edit_phone
            // 
            edit_phone.Location = new Point(102, 85);
            edit_phone.Name = "edit_phone";
            edit_phone.Size = new Size(587, 23);
            edit_phone.TabIndex = 5;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(16, 88);
            label11.Name = "label11";
            label11.Size = new Size(49, 15);
            label11.TabIndex = 4;
            label11.Text = "Telepon";
            // 
            // edit_name
            // 
            edit_name.Location = new Point(102, 56);
            edit_name.Name = "edit_name";
            edit_name.Size = new Size(587, 23);
            edit_name.TabIndex = 3;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(16, 59);
            label12.Name = "label12";
            label12.Size = new Size(39, 15);
            label12.TabIndex = 2;
            label12.Text = "Nama";
            // 
            // edit_type
            // 
            edit_type.DropDownStyle = ComboBoxStyle.DropDownList;
            edit_type.FormattingEnabled = true;
            edit_type.Items.AddRange(new object[] { "admin", "gudang", "kasir" });
            edit_type.Location = new Point(102, 26);
            edit_type.Name = "edit_type";
            edit_type.Size = new Size(587, 23);
            edit_type.TabIndex = 1;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(16, 29);
            label13.Name = "label13";
            label13.Size = new Size(56, 15);
            label13.TabIndex = 0;
            label13.Text = "Tipe User";
            // 
            // dg_user
            // 
            dg_user.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dg_user.Location = new Point(19, 418);
            dg_user.Name = "dg_user";
            dg_user.Size = new Size(721, 221);
            dg_user.TabIndex = 4;
            dg_user.CellClick += dg_user_CellClick;
            dg_user.CellContentClick += dg_user_CellContentClick;
            // 
            // txt_seach
            // 
            txt_seach.Location = new Point(67, 386);
            txt_seach.Name = "txt_seach";
            txt_seach.Size = new Size(228, 23);
            txt_seach.TabIndex = 5;
            txt_seach.TextChanged += txt_seach_TextChanged;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(19, 389);
            label14.Name = "label14";
            label14.Size = new Size(42, 15);
            label14.TabIndex = 6;
            label14.Text = "Search";
            // 
            // KelolaUser
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label14);
            Controls.Add(txt_seach);
            Controls.Add(dg_user);
            Controls.Add(groupBox2);
            Controls.Add(label1);
            Name = "KelolaUser";
            Size = new Size(766, 661);
            Load += KelolaUser_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dg_user).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private Button add_btnclear;
        private Button add_btnadd;
        private TextBox add_pw;
        private Label label7;
        private TextBox add_username;
        private Label label6;
        private TextBox add_alamat;
        private Label label5;
        private TextBox add_phone;
        private Label label4;
        private TextBox add_name;
        private Label label3;
        private ComboBox add_type;
        private Label label2;
        private GroupBox groupBox2;
        private Button edit_btncancel;
        private Button edit_btnedit;
        private Button btn_save;
        private TextBox edit_pw;
        private Label label8;
        private TextBox edit_username;
        private Label label9;
        private TextBox edit_alamat;
        private Label label10;
        private TextBox edit_phone;
        private Label label11;
        private TextBox edit_name;
        private Label label12;
        private ComboBox edit_type;
        private Label label13;
        private DataGridView dg_user;
        private TextBox txt_seach;
        private Label label14;
        private Button btn_delete;
        private Button btn_add;
        private Button btn_edit;
    }
}
