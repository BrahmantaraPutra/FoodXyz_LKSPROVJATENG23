namespace FoodXyz_LKSPROV23JABAR.Forms.AdminUI
{
    partial class LogActivity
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
            label2 = new Label();
            date_filter = new DateTimePicker();
            btn_filter = new Button();
            dg_log = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dg_log).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(265, 19);
            label1.Name = "label1";
            label1.Size = new Size(219, 47);
            label1.TabIndex = 0;
            label1.Text = "Log Activity";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 88);
            label2.Name = "label2";
            label2.Size = new Size(75, 15);
            label2.TabIndex = 1;
            label2.Text = "Pilih Tanggal";
            // 
            // date_filter
            // 
            date_filter.Location = new Point(21, 106);
            date_filter.Name = "date_filter";
            date_filter.Size = new Size(219, 23);
            date_filter.TabIndex = 2;
            date_filter.ValueChanged += date_filter_ValueChanged;
            // 
            // btn_filter
            // 
            btn_filter.BackColor = SystemColors.GradientActiveCaption;
            btn_filter.Location = new Point(246, 103);
            btn_filter.Name = "btn_filter";
            btn_filter.Size = new Size(108, 33);
            btn_filter.TabIndex = 3;
            btn_filter.Text = "Filter";
            btn_filter.UseVisualStyleBackColor = false;
            btn_filter.Click += btn_filter_Click;
            // 
            // dg_log
            // 
            dg_log.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dg_log.Location = new Point(21, 142);
            dg_log.Name = "dg_log";
            dg_log.Size = new Size(720, 365);
            dg_log.TabIndex = 4;
            dg_log.CellContentClick += dg_log_CellContentClick;
            // 
            // LogActivity
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dg_log);
            Controls.Add(btn_filter);
            Controls.Add(date_filter);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "LogActivity";
            Size = new Size(766, 661);
            Load += LogActivity_Load;
            ((System.ComponentModel.ISupportInitialize)dg_log).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private DateTimePicker date_filter;
        private Button btn_filter;
        private DataGridView dg_log;
    }
}
