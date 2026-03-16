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
    public partial class DeathScreen : UserControl
    {
        public DeathScreen(frmMainMenu mainMenu, frmGame game)
        {
            InitializeComponent();
            this.mainMenu = mainMenu;
            this.game = game;
        }

        frmMainMenu mainMenu;
        frmGame game;

        public void showDeathScreen(int kill, int level, int score)
        {
            lblKilled.Text = "Zombies Killed: " + Environment.NewLine + kill.ToString();
            lblLevel.Text = "Final Level: " + Environment.NewLine + level.ToString();
            lblScore.Text = "Final Score: " + Environment.NewLine + score.ToString();
        }

        private void picMainMenu_Click(object sender, EventArgs e)
        {
            this.Hide();
            game.Hide();
            mainMenu.Show();
        }

        private void picExit_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
