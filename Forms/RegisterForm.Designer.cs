namespace FoodXyz_LKSPROV23JABAR.Forms
{
    partial class RegisterForm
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
            btn_clear = new Button();
            btn_login = new Button();
            ck_pw = new CheckBox();
            link_login = new LinkLabel();
            label3 = new Label();
            txt_password = new TextBox();
            label2 = new Label();
            txt_fullname = new TextBox();
            label1 = new Label();
            label4 = new Label();
            txt_alamat = new TextBox();
            label5 = new Label();
            txt_hp = new TextBox();
            label6 = new Label();
            txt_username = new TextBox();
            SuspendLayout();
            // 
            // btn_clear
            // 
            btn_clear.Location = new Point(279, 344);
            btn_clear.Name = "btn_clear";
            btn_clear.Size = new Size(122, 40);
            btn_clear.TabIndex = 17;
            btn_clear.Text = "CLEAR";
            btn_clear.UseVisualStyleBackColor = true;
            btn_clear.Click += btn_clear_Click;
            // 
            // btn_login
            // 
            btn_login.Location = new Point(151, 344);
            btn_login.Name = "btn_login";
            btn_login.Size = new Size(122, 40);
            btn_login.TabIndex = 16;
            btn_login.Text = "REGISTER";
            btn_login.UseVisualStyleBackColor = true;
            btn_login.Click += btn_login_Click;
            // 
            // ck_pw
            // 
            ck_pw.AutoSize = true;
            ck_pw.Location = new Point(425, 301);
            ck_pw.Name = "ck_pw";
            ck_pw.Size = new Size(108, 19);
            ck_pw.TabIndex = 15;
            ck_pw.Text = "Show Password";
            ck_pw.UseVisualStyleBackColor = true;
            ck_pw.CheckedChanged += ck_pw_CheckedChanged;
            // 
            // link_login
            // 
            link_login.AutoSize = true;
            link_login.Location = new Point(12, 301);
            link_login.Name = "link_login";
            link_login.Size = new Size(68, 15);
            link_login.TabIndex = 14;
            link_login.TabStop = true;
            link_login.Text = "Login Form";
            link_login.LinkClicked += link_login_LinkClicked;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 263);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 13;
            label3.Text = "Password";
            // 
            // txt_password
            // 
            txt_password.Location = new Point(78, 260);
            txt_password.Name = "txt_password";
            txt_password.Size = new Size(455, 23);
            txt_password.TabIndex = 12;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 122);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 11;
            label2.Text = "Fullname";
            // 
            // txt_fullname
            // 
            txt_fullname.Location = new Point(78, 119);
            txt_fullname.Name = "txt_fullname";
            txt_fullname.Size = new Size(455, 23);
            txt_fullname.TabIndex = 10;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(175, 38);
            label1.Name = "label1";
            label1.Size = new Size(202, 50);
            label1.TabIndex = 9;
            label1.Text = "FOOD XYZ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 158);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 19;
            label4.Text = "Alamat";
            // 
            // txt_alamat
            // 
            txt_alamat.Location = new Point(78, 155);
            txt_alamat.Name = "txt_alamat";
            txt_alamat.Size = new Size(455, 23);
            txt_alamat.TabIndex = 18;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 195);
            label5.Name = "label5";
            label5.Size = new Size(45, 15);
            label5.TabIndex = 21;
            label5.Text = "No. HP";
            // 
            // txt_hp
            // 
            txt_hp.Location = new Point(78, 192);
            txt_hp.Name = "txt_hp";
            txt_hp.Size = new Size(455, 23);
            txt_hp.TabIndex = 20;
            txt_hp.KeyPress += txt_hp_KeyPress;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 230);
            label6.Name = "label6";
            label6.Size = new Size(60, 15);
            label6.TabIndex = 23;
            label6.Text = "Username";
            // 
            // txt_username
            // 
            txt_username.Location = new Point(78, 227);
            txt_username.Name = "txt_username";
            txt_username.Size = new Size(455, 23);
            txt_username.TabIndex = 22;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(545, 441);
            Controls.Add(label6);
            Controls.Add(txt_username);
            Controls.Add(label5);
            Controls.Add(txt_hp);
            Controls.Add(label4);
            Controls.Add(txt_alamat);
            Controls.Add(btn_clear);
            Controls.Add(btn_login);
            Controls.Add(ck_pw);
            Controls.Add(link_login);
            Controls.Add(label3);
            Controls.Add(txt_password);
            Controls.Add(label2);
            Controls.Add(txt_fullname);
            Controls.Add(label1);
            Name = "RegisterForm";
            Text = "RegisterForm";
            Load += RegisterForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_clear;
        private Button btn_login;
        private CheckBox ck_pw;
        private LinkLabel link_login;
        private Label label3;
        private TextBox txt_password;
        private Label label2;
        private TextBox txt_fullname;
        private Label label1;
        private Label label4;
        private TextBox txt_alamat;
        private Label label5;
        private TextBox txt_hp;
        private Label label6;
        private TextBox txt_username;
    }
}