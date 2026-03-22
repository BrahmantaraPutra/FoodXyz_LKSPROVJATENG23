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

namespace FoodXyz_LKSPROV23JABAR.Forms
{
    public partial class AdminControl : UserControl
    {
        private DataConnection _Context;
        private User _user;
        public AdminControl(User user)
        {
            InitializeComponent();
            _user = user;
            _Context = new DataConnection();
            txt_username.Text = _user.Username;
        }

        private void insertUpdate(int idUser, String aktivitas)
        {
            try
            {
                DateTime hariini = DateTime.Today;

                var logLama = _Context.Logs.FirstOrDefault(l =>
                                l.IdUser == idUser && l.Waktu >= hariini);

                if (logLama != null)
                {
                    _Context.Logs.Remove(logLama);
                }

                var logBaru = new Log
                {
                    IdUser = idUser,
                    Aktivitas = aktivitas,
                    Waktu = DateTime.Now
                };

                _Context.Logs.Add(logBaru);
                _Context.SaveChanges();
            }

            catch (Exception ex)
            {
                Console.WriteLine("Log Error: " + ex.Message);
            }
        }

        private void setActiveButton(Button aktif)
        {
            btn_log.BackColor = Color.White;
            btn_report.BackColor = Color.White;
            btn_user.BackColor = Color.White;

            aktif.BackColor = Color.SteelBlue;
        }

        private void Navigasi(UserControl content)
        {
            if (panel_content.Controls.Count > 0)
            {
                panel_content.Controls[0].Dispose();
                panel_content.Controls.Clear();
            }

            content.Dock = DockStyle.Fill;
            panel_content.Controls.Add(content);
        }



        private void AdminControl_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btn_logout_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Yakin untuk Logout?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                insertUpdate(_user.IdUser, "Logout");

                this.FindForm().Close();
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
            }

            else
            {
                return;
            }

        }

        private void panel_content_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn_log_Click(object sender, EventArgs e)
        {
            setActiveButton(btn_log);
            Navigasi(new AdminUI.LogActivity(_user));
        }

        private void btn_user_Click(object sender, EventArgs e)
        {
            setActiveButton(btn_user);
            Navigasi(new AdminUI.KelolaUser(_user));
        }

        private void btn_report_Click(object sender, EventArgs e)
        {
            setActiveButton(btn_report);
            Navigasi(new AdminUI.KelolaLaporant(_user));
        }
    }
}
