using _2DMovement.Properties;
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
    public partial class frmArmoury : Form
    {
        public frmArmoury()
        {
            InitializeComponent();
        }

        private bool boolSelected = false;
        public static int type = -1;

        frmMainMenu mainMenu;
        frmGame game;
        private void picConfirm_Click(object sender, EventArgs e)
        {
            this.Hide();
            game.Show();
        }

        private void picSelectShotgun_Click(object sender, EventArgs e)
        {
            picSelectShotgun.Enabled = false;
            picSelectShotgun.BackgroundImage = Resources.armourySelectedButton;
            if (!boolSelected)
            {
                picConfirm.Enabled = true;
                picConfirm.BackgroundImage = Resources.armouryConfirmButton;
            }
            type = 1;
            resetImages(picSelectShotgun);
        }

        private void picSelectSniper_Click(object sender, EventArgs e)
        {
            picSelectSniper.Enabled = false;
            picSelectSniper.BackgroundImage = Resources.armourySelectedButton;
            if (!boolSelected)
            {
                picConfirm.Enabled = true;
                picConfirm.BackgroundImage = Resources.armouryConfirmButton;
            }
            type = 2;
            resetImages(picSelectSniper);
        }

        private void resetImages(PictureBox current)
        {
            PictureBox[] pics = { picSelectAR, picSelectShotgun, picSelectSniper };
            foreach (PictureBox pic in pics)
            {
                if (pic != current)
                {
                    pic.BackgroundImage = Resources.armourySelectButton;
                    pic.Enabled = true;
                }
            }
        }

        private void resetAll()
        {
            picSelectShotgun.BackgroundImage = Resources.armourySelectButton;
            picSelectAR.BackgroundImage = Resources.armourySelectButton;
            picSelectShotgun.BackgroundImage = Resources.armourySelectButton;
            picConfirm.BackgroundImage= Resources.armouryConfirmedButton;

            picConfirm.Enabled = false;
            picSelectShotgun.Enabled = true;
            picSelectSniper.Enabled = true;
            picSelectAR.Enabled = true;

            type = -1;
        }

        private void picSelectAR_Click(object sender, EventArgs e)
        {
            picSelectAR.Enabled = false;
            picSelectAR.BackgroundImage = Resources.armourySelectedButton;
            if (!boolSelected)
            {
                picConfirm.Enabled = true;
                picConfirm.BackgroundImage = Resources.armouryConfirmButton;
            }
            type = 0;
            resetImages(picSelectAR);
        }

        private void picMainMenu_Click(object sender, EventArgs e)
        {
            this.Hide();
            mainMenu.Show();
            mainMenu.Focus();
        }

        private void frmArmoury_Load(object sender, EventArgs e)
        {
            mainMenu = new frmMainMenu();
            game = new frmGame();

            resetAll();
        }

        private void frmArmoury_FormClosing(object sender, FormClosingEventArgs e)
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

        private void label2_Click(object sender, EventArgs e)
        {
            picSelectAR_Click(sender, e);
        }

        private void label3_Click(object sender, EventArgs e)
        {
            picSelectShotgun_Click(sender, e);
        }

        private void label4_Click(object sender, EventArgs e)
        {
            picSelectSniper_Click(sender, e);
        }
    }
}
