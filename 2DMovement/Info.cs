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
    public partial class Info : Form
    {
        frmMainMenu mainMenu;

        public Info()
        {
            InitializeComponent();
        }

        private void picMainMenu_Click(object sender, EventArgs e)
        {
            this.Hide();
            mainMenu.Show();
            mainMenu.Focus();
        }

        private void Info_Load(object sender, EventArgs e)
        {
            mainMenu = new frmMainMenu();
        }
    }
}
