using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2DMovement
{
    public partial class frmMainMenu : Form
    {
        public frmMainMenu()
        {
            InitializeComponent();
            
        }

        frmArmoury armoury;
        Info info;

        private void btnStart_Click(object sender, EventArgs e)
        {
            this.Hide();
            armoury.Show();
        }

        private void frmMainMenu_Load(object sender, EventArgs e)
        {
            armoury = new frmArmoury();
            info = new Info();
        }

        private void frmMainMenu_FormClosing(object sender, FormClosingEventArgs e)
        {
            Environment.Exit(0);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Are you sure you want to exit?", "Exit", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                Environment.Exit(0);
            }
        }

        private void picInfo_Click(object sender, EventArgs e)
        {
            info.Show();
            this.Hide();
            info.Focus();
        }
    }
}
