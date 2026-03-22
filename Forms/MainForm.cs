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
using FoodXyz_LKSPROV23JABAR.Data;
using FoodXyz_LKSPROV23JABAR.Models;

namespace FoodXyz_LKSPROV23JABAR.Forms
{
    public partial class MainForm : Form
    {
        private DataConnection _Context;
        private User _user;
        public MainForm(User user)
        {
            InitializeComponent();
            _user = user;
            _Context = new DataConnection();
        }

        private void Content(UserControl content)
        {
            if (panel_content.Controls.Count > 0)
            {
                panel_content.Controls[0].Dispose();
                panel_content.Controls.Clear();
            }

            content.Dock = DockStyle.Fill;
            panel_content.Controls.Add(content);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (_user != null)
            {
                switch (_user.Role.ToLower())
                {
                    case "admin":
                        Content(new AdminControl(_user));
                        break;

                    case "gudang":
                        Content(new GudangControl(_user));
                        break;

                    case "kasir":
                        Content(new KasirControl(_user));
                        break;

                    default:
                        MessageBox.Show("Role tidak dikenali");
                        this.Close();
                        break;
                }
            }
        }

        private void panel_content_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
