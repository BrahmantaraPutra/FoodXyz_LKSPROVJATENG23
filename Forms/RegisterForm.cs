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
    public partial class RegisterForm : Form
    {
        private DataConnection _Context;
        public RegisterForm()
        {
            InitializeComponent();
            _Context = new DataConnection();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }

        private void link_login_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LoginForm form = new LoginForm();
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

        private void btn_clear_Click(object sender, EventArgs e)
        {
            txt_password.Clear();
            txt_alamat.Clear();
            txt_fullname.Clear();
            txt_hp.Clear();
            txt_username.Clear();
        }

        private void txt_hp_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsDigit(e.KeyChar) && !char.IsSymbol(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            String fullname = txt_fullname.Text;
            String username = txt_username.Text;
            String password = txt_password.Text;
            String phone = txt_hp.Text;
            String alamat = txt_alamat.Text;

            if (String.IsNullOrEmpty(fullname) || String.IsNullOrEmpty(username) || String.IsNullOrEmpty(password) || String.IsNullOrEmpty(alamat) && String.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Semua field wajib di isi");
                return;
            }

            var existUser = _Context.Users.FirstOrDefault(u => u.Username == username);

            if (existUser != null)
            {
                MessageBox.Show("Username sudah terdaftar");
                return;
            }

            User newuser = new User
            {
                Fullname = fullname,
                Username = username,
                Password = password,
                Alamat = alamat,
                Telpon = phone,
                Role = "pelanggan"
            };

            _Context.Users.Add(newuser);
            _Context.SaveChanges();

            MessageBox.Show("Registrasi Berhasil");
            LoginForm form = new LoginForm();
            form.Show();
            this.Hide();
        }
    }
}
