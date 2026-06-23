using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using IQTestApp.Utils;

namespace IQTestApp
{
    public partial class About : Form
    {
        public About()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            UITheme.StyleHomeIcon(pbHome);
        }

        private void btnQuitApp_Click(object sender, EventArgs e)
        {
            if (UITheme.ConfirmExit()) Application.Exit();
        }

        private void pbHome_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Close();
        }
    }
}
