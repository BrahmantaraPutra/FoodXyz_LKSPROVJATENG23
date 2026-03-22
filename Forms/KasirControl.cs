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
    public partial class KasirControl : UserControl
    {
        private DataConnection _Context;
        private User _user;
        private List<carditem> _cart = new List<carditem>();
        private List<Barang> _listBarang;
        public KasirControl(User user)
        {
            InitializeComponent();
            _user = user;
            _Context = new DataConnection();
            txt_username.Text = _user.Username;
        }

        private void loadBarang()
        {
            _listBarang = _Context.Barangs.ToList();
            txt_menu.DataSource = _listBarang;
            txt_menu.DisplayMember = "NamaBarang";
            txt_menu.ValueMember = "IdBarang";
            txt_menu.SelectedIndex = -1;
        }

        private void resetForm()
        {
            txt_menu.SelectedIndex = -1;
            txt_jumlah.Value = 0;
            txt_satuan.Text = "0";
            txt_total.Text = "0";
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void panel_content_Paint(object sender, PaintEventArgs e)
        {

        }

        private void KasirControl_Load(object sender, EventArgs e)
        {
            loadBarang();
            resetForm();
        }

        private void btn_reset_Click(object sender, EventArgs e)
        {
            resetForm();
        }

        private void txt_menu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txt_menu.SelectedItem is Barang selected)
            {
                txt_satuan.Text = selected.HargaSatuan.ToString();
                HitungSubTotal();
            }
        }

        private void HitungSubTotal()
        {
            if (long.TryParse(txt_satuan.Text, out long harga))
            {
                long total = harga * (int)txt_jumlah.Value;
                txt_total.Text = total.ToString();
            }
        }

        private void txt_total_TextChanged(object sender, EventArgs e)
        {
            HitungSubTotal();
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (txt_menu.SelectedItem is Barang selected && txt_jumlah.Value > 0)
            {
                var item = new carditem
                {
                    idBarang = selected.IdBarang,
                    kodeBarng = selected.KodeBarang,
                    namaBarng = selected.NamaBarang,
                    hargaSatuan = selected.HargaSatuan,
                    jumlah = (int)txt_jumlah.Value,
                    subTotal = long.Parse(txt_total.Text)
                };

                _cart.Add(item);
                refreshGrid();
                resetForm();
            }
        }

        private void refreshGrid()
        {
            dg_keranjang.DataSource = null;
            dg_keranjang.DataSource = _cart;

            long total = _cart.Sum(x => x.subTotal);
            txt_nominaltotal.Text = "Rp. " + total.ToString("N0");
            HitungKembalian();
        }

        private void dg_keranjang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txt_suptotal_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_nominaltotal_Click(object sender, EventArgs e)
        {

        }

        private void txt_nominalkembalian_Click(object sender, EventArgs e)
        {

        }

        private void btn_print_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Fitur Print struk siap dicetak.");
        }

        private void btn_simpan_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0) return;

            try
            {

                foreach (var item in _cart)
                {
                    var transaksi = new Transaksi
                    {
                        NoTransaksi = "TRX-" + DateTime.Now.Ticks,
                        TglTransaksi = DateTime.Now,
                        TotalBayar = item.subTotal, 
                        IdUser = _user.IdUser,
                        IdBarang = item.idBarang 
                    };

                    _Context.Transaksis.Add(transaksi);

                    var barang = _Context.Barangs.FirstOrDefault(b => b.IdBarang == item.idBarang);
                    if (barang != null)
                    {
                        barang.JumlahBarang -= item.jumlah;
                    }
                }

                _Context.SaveChanges();
                MessageBox.Show("Transaksi Berhasil Disimpan!");

                _cart.Clear();
                refreshGrid();
                txt_suptotal.Clear();
                txt_nominalkembalian.Text = "0";
            }
            catch (Exception ex)
            {
                var message = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show("Gagal simpan: " + message);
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

        private void txt_jumlah_ValueChanged(object sender, EventArgs e)
        {
            HitungSubTotal();
        }

        private void txt_bayar_TextChanged(object sender, EventArgs e)
        {
            HitungKembalian();
        }

        private void HitungKembalian()
        {
            long totalBelanja = _cart.Sum(x => x.subTotal);

            if (long.TryParse(txt_suptotal.Text, out long uangBayar))
            {
                long kembali = uangBayar - totalBelanja;
                txt_nominalkembalian.Text = kembali >= 0 ? kembali.ToString("N0") : "0";
            }
            else
            {
                txt_nominalkembalian.Text = "0";
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void KasirControl_Load_1(object sender, EventArgs e)
        {
            loadBarang();
            resetForm();
        }

        private void txt_jumlah_ValueChanged_1(object sender, EventArgs e)
        {
            HitungSubTotal();
        }

        private void btn_bayar_Click(object sender, EventArgs e)
        {
            long totalBelanja = _cart.Sum(x => x.subTotal);

            if (long.TryParse(txt_suptotal.Text, out long uangBayar))
            {
                long kembalian = uangBayar - totalBelanja;

                if (kembalian < 0)
                {
                    MessageBox.Show("Uang pembayaran kurang!");
                    txt_nominalkembalian.Text = "0";
                }
                else
                {
                    txt_nominalkembalian.Text = kembalian.ToString("N0");
                }
            }
            else
            {
                MessageBox.Show("Masukkan nominal uang yang valid!");
            }
        }
    }
}