namespace FoodXyz_LKSPROV23JABAR.Forms
{
    partial class AdminControl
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
            panel1 = new Panel();
            btn_logout = new Button();
            btn_report = new Button();
            btn_user = new Button();
            btn_log = new Button();
            txt_username = new Label();
            label1 = new Label();
            panel_content = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(btn_logout);
            panel1.Controls.Add(btn_report);
            panel1.Controls.Add(btn_user);
            panel1.Controls.Add(btn_log);
            panel1.Controls.Add(txt_username);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(218, 661);
            panel1.TabIndex = 0;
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
            // btn_report
            // 
            btn_report.Location = new Point(12, 202);
            btn_report.Name = "btn_report";
            btn_report.Size = new Size(190, 36);
            btn_report.TabIndex = 4;
            btn_report.Text = "Kelola Laporan";
            btn_report.UseVisualStyleBackColor = true;
            btn_report.Click += btn_report_Click;
            // 
            // btn_user
            // 
            btn_user.Location = new Point(12, 160);
            btn_user.Name = "btn_user";
            btn_user.Size = new Size(190, 36);
            btn_user.TabIndex = 3;
            btn_user.Text = "Kelola User";
            btn_user.UseVisualStyleBackColor = true;
            btn_user.Click += btn_user_Click;
            // 
            // btn_log
            // 
            btn_log.Location = new Point(12, 118);
            btn_log.Name = "btn_log";
            btn_log.Size = new Size(190, 36);
            btn_log.TabIndex = 2;
            btn_log.Text = "Log Activity";
            btn_log.UseVisualStyleBackColor = true;
            btn_log.Click += btn_log_Click;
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
            label1.Click += label1_Click;
            // 
            // panel_content
            // 
            panel_content.Dock = DockStyle.Fill;
            panel_content.Location = new Point(218, 0);
            panel_content.Name = "panel_content";
            panel_content.Size = new Size(766, 661);
            panel_content.TabIndex = 1;
            panel_content.Paint += panel_content_Paint;
            // 
            // AdminControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel_content);
            Controls.Add(panel1);
            Name = "AdminControl";
            Size = new Size(984, 661);
            Load += AdminControl_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label txt_username;
        private Label label1;
        private Button btn_user;
        private Button btn_log;
        private Button btn_logout;
        private Button btn_report;
        private Panel panel_content;
    }
}
