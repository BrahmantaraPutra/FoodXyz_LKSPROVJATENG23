using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FoodXyz_LKSPROV23JABAR.Data;
using FoodXyz_LKSPROV23JABAR.Models;

namespace FoodXyz_LKSPROV23JABAR.Forms.AdminUI
{
    public partial class LogActivity : UserControl
    {
        private DataConnection _Context;
        private User _user;

        public LogActivity(User user)
        {
            InitializeComponent();
            _user = user;
            _Context = new DataConnection();
        }
        private void LoadDataLog(DateTime? filterdate = null)
        {
            try
            {
                var query = from l in _Context.Logs
                            join u in _Context.Users on l.IdUser equals u.IdUser
                            select new
                            {
                                Id_log = l.IdLog,
                                Username = u.Username,
                                Waktu = l.Waktu,
                                Aktivitas = l.Aktivitas,
                            };
                if(filterdate.HasValue)
                {
                    DateTime TanggalPilih = filterdate.Value.Date;
                    DateTime besoknya = TanggalPilih.AddDays(1);

                    query = query.Where(x => x.Waktu >= TanggalPilih && x.Waktu < besoknya);
                }

                dg_log.DataSource = query.OrderByDescending(x => x.Waktu).ToList();

                aturGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void aturGrid()
        {
            if(dg_log.Columns.Count > 0)
            {
                dg_log.Columns["ID_Log"].HeaderText = "ID Log";
                dg_log.Columns["Username"].HeaderText = "Username";
                dg_log.Columns["Waktu"].HeaderText = "Waktu Aktivitas";
                dg_log.Columns["Aktivitas"].HeaderText = "Aktivitas";

                dg_log.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                dg_log.Columns["Waktu"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
            }
        }

        private void LogActivity_Load(object sender, EventArgs e)
        {
            LoadDataLog();
        }

        private void date_filter_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btn_filter_Click(object sender, EventArgs e)
        {
            LoadDataLog(date_filter.Value);
        }

        private void dg_log_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
