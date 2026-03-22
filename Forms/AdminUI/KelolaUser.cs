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
    public partial class KelolaUser : UserControl
    {
        private DataConnection _Context;
        private User _user;
        private int _selected;
        private string _mode = "";
        public KelolaUser(User user)
        {
            InitializeComponent();
            _Context = new DataConnection();
            _user = user;
        }


        private void loaddata(string seacrh = "")
        {
            var query = _Context.Users.AsQueryable();
            if (!string.IsNullOrEmpty(seacrh))
            {
                query = query.Where(u => u.Fullname.Contains(seacrh) || u.Username.Contains(seacrh));
            }
            dg_user.DataSource = query.ToList();
        }

        private void setDate(bool isWriting)
        {
            edit_username.ReadOnly = !isWriting;
            edit_name.ReadOnly = !isWriting;
            edit_phone.ReadOnly = !isWriting;
            edit_type.Enabled = isWriting;
            edit_pw.ReadOnly = !isWriting;
            edit_alamat.ReadOnly = !isWriting;

            btn_save.Enabled = isWriting;
            btn_delete.Enabled = !isWriting && _selected != 0;
            btn_add.Enabled = !isWriting;
            btn_edit.Enabled = !isWriting && _selected != 0;

        }

        private void ClearInput()
        {
            edit_alamat.Clear();
            edit_username.Clear();
            edit_pw.Clear();
            edit_phone.Clear();
            edit_name.Clear();
            edit_type.SelectedIndex = -1;
            _selected = 0;
        }

        private void KelolaUser_Load(object sender, EventArgs e)
        {
            loaddata();
            setDate(false);
        }

        private void dg_user_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(edit_name.Text) || edit_type.SelectedIndex == -1)
            {
                MessageBox.Show("Data belum lengkap!");
                return;
            }

            if (_mode == "add")
            {
                var newuser = new User
                {
                    Fullname = edit_name.Text,
                    Username = edit_username.Text,
                    Password = edit_pw.Text,
                    Alamat = edit_alamat.Text,
                    Telpon = edit_phone.Text,
                    Role = edit_type.Text
                };

                _Context.Users.Add(newuser);
            }
            else if (_mode == "edit")
            {
                var userEdit = _Context.Users.FirstOrDefault(u => u.IdUser == _selected);
                if (userEdit != null)
                {
                    userEdit.Fullname = edit_name.Text;
                    userEdit.Username = edit_username.Text;
                    userEdit.Telpon = edit_phone.Text;
                    userEdit.Password = edit_pw.Text;
                    userEdit.Role = edit_type.Text;
                    userEdit.Alamat = edit_alamat.Text;

               
                }
            }

            _Context.SaveChanges();
            _Context.ChangeTracker.Clear();
            MessageBox.Show("Data berhasil disimpan");
            loaddata();
            ClearInput();
            setDate(false);
            _mode = "";
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            _selected = 0;
            _mode = "add";
            ClearInput();
            setDate(true);
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (_selected == 0) return;

            var dr = MessageBox.Show("Yakin ingin menghapus data ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                var userToDelete = _Context.Users.FirstOrDefault(u => u.IdUser == _selected);
                if (userToDelete != null)
                {
                    _Context.Users.Remove(userToDelete);
                    _Context.SaveChanges();
                    loaddata();
                    ClearInput();
                    setDate(false);
                }
            }
        }

        private void txt_seach_TextChanged(object sender, EventArgs e)
        {
            loaddata(txt_seach.Text);
        }

        private void dg_user_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _selected = int.Parse(dg_user.Rows[e.RowIndex].Cells["IdUser"].Value.ToString());
                edit_name.Text = dg_user.Rows[e.RowIndex].Cells["fullname"].Value.ToString();
                edit_alamat.Text = dg_user.Rows[e.RowIndex].Cells["alamat"].Value.ToString();
                edit_phone.Text = dg_user.Rows[e.RowIndex].Cells["telpon"].Value.ToString();
                edit_type.Text = dg_user.Rows[e.RowIndex].Cells["role"].Value.ToString();
                edit_username.Text = dg_user.Rows[e.RowIndex].Cells["username"].Value.ToString();
                edit_pw.Text = dg_user.Rows[e.RowIndex].Cells["password"].Value.ToString();

                _mode = "";
                setDate(false);
            }
        }

        private void btn_edit_Click_1(object sender, EventArgs e)
        {
            if (_selected == 0) return;
            _mode = "edit";
            setDate(true);
        }
    }
}
