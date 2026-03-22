using FoodXyz_LKSPROV23JABAR.Data;
using FoodXyz_LKSPROV23JABAR.Models;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.IO;

namespace FoodXyz_LKSPROV23JABAR.Forms.AdminUI
{
    public partial class KelolaLaporant : UserControl
    {
        private DataConnection _Context;
        private User _user;
        public KelolaLaporant(User user)
        {
            InitializeComponent();
            _user = user;
            _Context = new DataConnection();
            setupChart();
        }

        private void setupChart()
        {
            chart_report.Series.Clear();
            var series = new Series("Pendapatan");
            series.ChartType = SeriesChartType.Column;
            chart_report.Series.Add(series);
        }

        private void loadData(DateTime? filterdate = null)
        {

        }

        private void KelolaLaporant_Load(object sender, EventArgs e)
        {

        }

        private void start_date_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btn_filter_Click(object sender, EventArgs e)
        {
            DateTime start = start_date.Value.Date;
            DateTime end = end_date.Value.Date.AddDays(1).AddTicks(-1);

            var rawData = _Context.Transaksis.ToList();

            var filter = rawData
                .Where(t => {
                    DateTime tgl = Convert.ToDateTime(t.TglTransaksi.ToString());
                    return tgl >= start && tgl <= end;
                })
                .Select(t => new
                {
                    t.NoTransaksi,
                    Tanggal = Convert.ToDateTime(t.TglTransaksi.ToString()),
                    t.TotalBayar
                }).ToList();

            dg_report.DataSource = filter;

            chart_report.Series["Pendapatan"].Points.Clear();
            var grouping = filter
                .GroupBy(x => x.Tanggal.ToString("dd/MM/yyyy"))
                .Select(g => new { Tanggal = g.Key, Total = g.Sum(x => x.TotalBayar) });

            foreach (var item in grouping)
            {
                chart_report.Series["Pendapatan"].Points.AddXY(item.Tanggal, item.Total);
            }
        }

        private void btn_export_Click(object sender, EventArgs e)
        {
            if (dg_report.Rows.Count == 0)
            {
                MessageBox.Show("Tidak ada data untuk diekspor!");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel Files (*.xlsx)|*.xlsx";
            sfd.FileName = "Laporan_Transaksi_" + DateTime.Now.ToString("yyyyMMdd");

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
                    using (OfficeOpenXml.ExcelPackage pck = new OfficeOpenXml.ExcelPackage())
                    {
                        OfficeOpenXml.ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Laporan");

                        ws.Cells[1, 1].Value = "Nomor Transaksi";
                        ws.Cells[1, 2].Value = "Tanggal Transaksi";
                        ws.Cells[1, 3].Value = "Total Bayar";

                        for (int i = 0; i < dg_report.Rows.Count; i++)
                        {
                            ws.Cells[i + 2, 1].Value = dg_report.Rows[i].Cells[0].Value;

                            object valDate = dg_report.Rows[i].Cells[1].Value;
                            ws.Cells[i + 2, 2].Value = Convert.ToDateTime(valDate).ToString("dd/MM/yyyy");

                            ws.Cells[i + 2, 3].Value = dg_report.Rows[i].Cells[2].Value;
                        }

                        ws.Cells.AutoFitColumns();
                        File.WriteAllBytes(sfd.FileName, pck.GetAsByteArray());
                    }
                    MessageBox.Show("Export Excel Berhasil!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal Export: " + ex.Message);
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}