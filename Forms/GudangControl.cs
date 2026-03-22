using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FoodXyz_LKSPROV23JABAR.Data;
using FoodXyz_LKSPROV23JABAR.Models;

namespace FoodXyz_LKSPROV23JABAR.Forms
{
    public partial class GudangControl : UserControl
    {
        private DataConnection _Context;
        private User _user;
        private int _selected;
        private string _mode = "";

        public GudangControl(User user)
        {
            InitializeComponent();
            _user = user;
            _Context = new DataConnection();
            txt_username.Text = _user.Username;

            loadData();
            setMode(false);
        }

        private void loadData(string search = "")
        {
            var query = _Context.Barangs.AsQueryable();
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(b => b.NamaBarang.Contains(search) || b.KodeBarang.Contains(search));
            }

            dg_barang.DataSource = query.ToList();
        }

        private void setMode(bool Write)
        {
            txt_namabarang.ReadOnly = !Write;
            txt_harga.ReadOnly = !Write;
            txt_code.ReadOnly = !Write;
            num_jum.Enabled = Write;
            date_ex.Enabled = Write;
            cb_satuan.Enabled = Write;

            btn_add.Enabled = !Write;
            btn_delete.Enabled = !Write && _selected != 0;
            btn_edit.Enabled = !Write && _selected != 0;
            btn_save.Enabled = Write;
        }

        private void clear()
        {
            txt_namabarang.Clear();
            txt_code.Clear();
            txt_harga.Clear();
            num_jum.Value = 0;
            cb_satuan.SelectedIndex = -1;
            date_ex.Value = DateTime.Today;
            _selected = 0;
        }

        private void insertUpdate(int idUser, String aktivitas)
        {
            try
            {
                DateTime hariini = DateTime.Today;
                var Loglama = _Context.Logs.FirstOrDefault(l => l.IdUser == idUser && l.Waktu >= hariini);

                if (Loglama != null)
                {
                    _Context.Logs.Remove(Loglama);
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
                Console.WriteLine(ex.ToString());
            }
        }

        private void GudangControl_Load(object sender, EventArgs e)
        {
            loadData();
            setMode(false);
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            _mode = "add";
            clear();
            setMode(true);
        }

        private void btn_edit_Click(object sender, EventArgs e)
        {
            if (_selected == 0) return;
            _mode = "edit";
            setMode(true);
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (_selected == 0) return;

            var dr = MessageBox.Show("Hapus barang ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                var barang = _Context.Barangs.FirstOrDefault(b => b.IdBarang == _selected);
                if (barang != null)
                {
                    _Context.Barangs.Remove(barang);
                    _Context.SaveChanges();
                    loadData();
                    clear();
                    setMode(false);
                }
            }
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_namabarang.Text) || string.IsNullOrEmpty(txt_code.Text) || cb_satuan.SelectedIndex == -1)
            {
                MessageBox.Show("Lengkapi data barang");
                return;
            }

            try
            {
                if (_mode == "add")
                {
                    var b = new Barang
                    {
                        KodeBarang = txt_code.Text,
                        NamaBarang = txt_namabarang.Text,
                        ExpiredDate = DateOnly.FromDateTime(date_ex.Value),
                        HargaSatuan = long.Parse(txt_harga.Text),
                        JumlahBarang = (int)num_jum.Value,
                        Satuan = cb_satuan.Text
                    };
                    _Context.Barangs.Add(b);
                }
                else if (_mode == "edit")
                {
                    var b = _Context.Barangs.FirstOrDefault(x => x.IdBarang == _selected);
                    if (b != null)
                    {
                        b.KodeBarang = txt_code.Text;
                        b.NamaBarang = txt_namabarang.Text;
                        b.ExpiredDate = DateOnly.FromDateTime(date_ex.Value);
                        b.HargaSatuan = long.Parse(txt_harga.Text);
                        b.JumlahBarang = (int)num_jum.Value;
                        b.Satuan = cb_satuan.Text;

                        _Context.Entry(b).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                    }
                }

                _Context.SaveChanges();
                _Context.ChangeTracker.Clear();
                MessageBox.Show("Data Berhasil Disimpan");

                loadData();
                clear();
                setMode(false);
                _mode = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            loadData(txt_search.Text);
        }

        private void dg_barang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dg_barang.Rows[e.RowIndex];
                _selected = int.Parse(row.Cells[0].Value.ToString());

                txt_code.Text = row.Cells[1].Value.ToString();
                txt_namabarang.Text = row.Cells[2].Value.ToString();

                if (row.Cells[3].Value is DateOnly expiredDate)
                {
                    date_ex.Value = expiredDate.ToDateTime(TimeOnly.MinValue);
                }

                num_jum.Value = Convert.ToDecimal(row.Cells[4].Value);
                cb_satuan.Text = row.Cells[5].Value.ToString();
                txt_harga.Text = row.Cells[6].Value.ToString();

                _mode = "";
                setMode(false);
            }
        }

        private void txt_harga_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btn_logout_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Yakin untuk Logout?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                insertUpdate(_user.IdUser, "Logout");
                this.FindForm().Close();
                LoginForm form = new LoginForm();
                form.Show();
            }
        }

        private void panel_content_Paint(object sender, PaintEventArgs e)

        {



        }

        private void txt_code_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}