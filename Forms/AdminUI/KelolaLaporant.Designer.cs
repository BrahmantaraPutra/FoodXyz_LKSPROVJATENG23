namespace FoodXyz_LKSPROV23JABAR.Forms.AdminUI
{
    partial class KelolaLaporant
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            label1 = new Label();
            label2 = new Label();
            start_date = new DateTimePicker();
            end_date = new DateTimePicker();
            label3 = new Label();
            btn_filter = new Button();
            dg_report = new DataGridView();
            chart_report = new System.Windows.Forms.DataVisualization.Charting.Chart();
            btn_export = new Button();
            ((System.ComponentModel.ISupportInitialize)dg_report).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chart_report).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(216, 18);
            label1.Name = "label1";
            label1.Size = new Size(325, 47);
            label1.TabIndex = 2;
            label1.Text = "Laporan Penjualan";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 93);
            label2.Name = "label2";
            label2.Size = new Size(78, 15);
            label2.TabIndex = 3;
            label2.Text = "Tanggal Awal";
            // 
            // start_date
            // 
            start_date.Location = new Point(25, 111);
            start_date.Name = "start_date";
            start_date.Size = new Size(204, 23);
            start_date.TabIndex = 4;
            start_date.ValueChanged += start_date_ValueChanged;
            // 
            // end_date
            // 
            end_date.Location = new Point(249, 111);
            end_date.Name = "end_date";
            end_date.Size = new Size(204, 23);
            end_date.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(249, 93);
            label3.Name = "label3";
            label3.Size = new Size(80, 15);
            label3.TabIndex = 5;
            label3.Text = "Tanggal Akhir";
            // 
            // btn_filter
            // 
            btn_filter.Location = new Point(466, 104);
            btn_filter.Name = "btn_filter";
            btn_filter.Size = new Size(127, 30);
            btn_filter.TabIndex = 7;
            btn_filter.Text = "Filter";
            btn_filter.UseVisualStyleBackColor = true;
            btn_filter.Click += btn_filter_Click;
            // 
            // dg_report
            // 
            dg_report.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dg_report.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dg_report.Location = new Point(25, 150);
            dg_report.Name = "dg_report";
            dg_report.Size = new Size(715, 222);
            dg_report.TabIndex = 8;
            // 
            // chart_report
            // 
            chartArea1.Name = "ChartArea1";
            chart_report.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chart_report.Legends.Add(legend1);
            chart_report.Location = new Point(25, 398);
            chart_report.Name = "chart_report";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Omset";
            chart_report.Series.Add(series1);
            chart_report.Size = new Size(432, 224);
            chart_report.TabIndex = 9;
            chart_report.Text = "chart1";
            // 
            // btn_export
            // 
            btn_export.Location = new Point(480, 398);
            btn_export.Name = "btn_export";
            btn_export.Size = new Size(113, 46);
            btn_export.TabIndex = 10;
            btn_export.Text = "Export";
            btn_export.UseVisualStyleBackColor = true;
            btn_export.Click += btn_export_Click;
            // 
            // KelolaLaporant
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btn_export);
            Controls.Add(chart_report);
            Controls.Add(dg_report);
            Controls.Add(btn_filter);
            Controls.Add(end_date);
            Controls.Add(label3);
            Controls.Add(start_date);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "KelolaLaporant";
            Size = new Size(766, 661);
            Load += KelolaLaporant_Load;
            ((System.ComponentModel.ISupportInitialize)dg_report).EndInit();
            ((System.ComponentModel.ISupportInitialize)chart_report).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private DateTimePicker start_date;
        private DateTimePicker end_date;
        private Label label3;
        private Button btn_filter;
        private DataGridView dg_report;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_report;
        private Button btn_export;
    }
}
