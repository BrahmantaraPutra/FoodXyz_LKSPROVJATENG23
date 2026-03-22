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
    public partial class LoginForm : Form
    {
        private DataConnection _Context;
        public LoginForm()
        {
            InitializeComponent();
            _Context = new DataConnection();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void link_regis_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegisterForm form = new RegisterForm();
            form.Show();
            this.Hide();
        }

        private void ck_pw_CheckedChanged(object sender, EventArgs e)
        {
            if (ck_pw.Checked)
            {
                txt_password.UseSystemPasswordChar = false;
            }

            else
            {
                txt_password.UseSystemPasswordChar = true;
            }
        }

        private void insertUpdate(int idUser, String aktivitas)
        {
            try
            {
                DateTime hariini = DateTime.Today;

                var logLama = _Context.Logs.FirstOrDefault(l =>
                                l.IdUser == idUser && l.Waktu >= hariini);

                if(logLama != null)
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
                Console.WriteLine("Log Error: "+ ex.Message);
            }
        }
        private void btn_login_Click(object sender, EventArgs e)
        {
            String username = txt_username.Text;
            String password = txt_password.Text;

            if (String.IsNullOrEmpty(username) || String.IsNullOrEmpty(password))
            {
                MessageBox.Show("Username dan Password wajib diisi");
                return;
            }

            var user = _Context.Users.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user != null)
            {
                insertUpdate(user.IdUser, "Login");

                MessageBox.Show("Selamat Datang " + user.Fullname);
                MainForm form = new MainForm(user);
                form.Show();
                this.Hide();
            }

            else
            {
                MessageBox.Show("Username atau Password salah");
                return;
            }
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            txt_username.Clear();
            txt_password.Clear();
        }
    }
}
