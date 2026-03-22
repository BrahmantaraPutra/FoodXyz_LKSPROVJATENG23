namespace FoodXyz_LKSPROV23JABAR.Forms
{
    partial class LoginForm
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
            label1 = new Label();
            txt_username = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txt_password = new TextBox();
            link_regis = new LinkLabel();
            ck_pw = new CheckBox();
            btn_login = new Button();
            btn_clear = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(175, 30);
            label1.Name = "label1";
            label1.Size = new Size(202, 50);
            label1.TabIndex = 0;
            label1.Text = "FOOD XYZ";
            // 
            // txt_username
            // 
            txt_username.Location = new Point(78, 111);
            txt_username.Name = "txt_username";
            txt_username.Size = new Size(455, 23);
            txt_username.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 114);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 2;
            label2.Text = "Username";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 154);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 4;
            label3.Text = "Password";
            // 
            // txt_password
            // 
            txt_password.Location = new Point(78, 151);
            txt_password.Name = "txt_password";
            txt_password.Size = new Size(455, 23);
            txt_password.TabIndex = 3;
            txt_password.UseSystemPasswordChar = true;
            // 
            // link_regis
            // 
            link_regis.AutoSize = true;
            link_regis.Location = new Point(12, 191);
            link_regis.Name = "link_regis";
            link_regis.Size = new Size(80, 15);
            link_regis.TabIndex = 5;
            link_regis.TabStop = true;
            link_regis.Text = "Register Form";
            link_regis.LinkClicked += link_regis_LinkClicked;
            // 
            // ck_pw
            // 
            ck_pw.AutoSize = true;
            ck_pw.Location = new Point(425, 190);
            ck_pw.Name = "ck_pw";
            ck_pw.Size = new Size(108, 19);
            ck_pw.TabIndex = 6;
            ck_pw.Text = "Show Password";
            ck_pw.UseVisualStyleBackColor = true;
            ck_pw.CheckedChanged += ck_pw_CheckedChanged;
            // 
            // btn_login
            // 
            btn_login.Location = new Point(151, 230);
            btn_login.Name = "btn_login";
            btn_login.Size = new Size(122, 40);
            btn_login.TabIndex = 7;
            btn_login.Text = "LOGIN";
            btn_login.UseVisualStyleBackColor = true;
            btn_login.Click += btn_login_Click;
            // 
            // btn_clear
            // 
            btn_clear.Location = new Point(279, 230);
            btn_clear.Name = "btn_clear";
            btn_clear.Size = new Size(122, 40);
            btn_clear.TabIndex = 8;
            btn_clear.Text = "CLEAR";
            btn_clear.UseVisualStyleBackColor = true;
            btn_clear.Click += btn_clear_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(545, 316);
            Controls.Add(btn_clear);
            Controls.Add(btn_login);
            Controls.Add(ck_pw);
            Controls.Add(link_regis);
            Controls.Add(label3);
            Controls.Add(txt_password);
            Controls.Add(label2);
            Controls.Add(txt_username);
            Controls.Add(label1);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LoginForm";
            Load += LoginForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txt_username;
        private Label label2;
        private Label label3;
        private TextBox txt_password;
        private LinkLabel link_regis;
        private CheckBox ck_pw;
        private Button btn_login;
        private Button btn_clear;
    }
}