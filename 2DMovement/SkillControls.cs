using _2DMovement.Properties;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media;


namespace _2DMovement
{
    public partial class SkillControls : UserControl
    {
        public SkillControls(frmGame game)
        {
            InitializeComponent();
            this.game = game;
        }

        frmGame game;

        private int availablePoints;

        // Health, Damage, Speed, Bullet Speed, Pierce, Bullet Count, Fire Rate
        // 0,      1,      2,     3,            4,      5,            6.
        private int[] costs = { 1, 1, 2, 1, 3, 5, 2 };
        private int[] inputs = {0, 0, 0, 0, 0, 0, 0 };
        private int[] tempInputs = { 0, 0, 0, 0, 0, 0, 0 };
        private double[] values = { 0, 0, 0, 0, 0, 0, 0 };
        private double[] tempValues = { 0, 0, 0, 0, 0, 0, 0 };

        private WaveOutEvent skillUpSound;
        private WaveOutEvent skillDownSound;
        private AudioFileReader skillUpReader;
        private AudioFileReader skillDownReader;


        public void showPanel()
        {
            availablePoints = game.plr.skillPoints;
            resetTempInputs();
            setInputs();
            updateValues();
            updateText();
            displayCosts();

        }

        public void resetTempInputs()
        {
            for (int i = 0; i < 7; i++)
                tempInputs[i] = 0;
        }

        public void setInputs()
        {
            inputs[0] = game.plr.pointsInHealth;
            inputs[1] = game.plr.pointsInDamage;
            inputs[2] = game.plr.pointsInSpeed;
            inputs[3] = game.plr.pointsInBulletRange;
            inputs[4] = game.plr.pointsInPierce;
            inputs[5] = game.plr.pointsInBulletCount;
            inputs[6] = game.plr.pointsInFireRate;
        }

        public void updateValues()
        {
            values[0] = game.plr.playerMaxHealth;
            values[1] = game.plr.damage;
            values[2] = game.plr.acceleration;
            values[3] = game.plr.bulletRange;
            values[4] = game.plr.pierce;
            values[5] = game.plr.bulletCount;
            values[6] = game.plr.fireRate;
        }

        public void displayValues()
        {
            lblHealthPoint.Text = "Points in Health: " + (inputs[0] + tempInputs[0]).ToString();
            lblDamagePoint.Text = "Points in Damage: " + (inputs[1] + tempInputs[1]).ToString();
            lblSpeedPoint.Text = "Points in Speed: " + (inputs[2] + tempInputs[2]).ToString();
            lblRangePoint.Text = "Points in Range: " + (inputs[3] + tempInputs[3]).ToString();
            lblPiercePoint.Text = "Points in Pierce: " + (inputs[4] + tempInputs[4]).ToString();
            lblBCountPoint.Text = "Points in Bullet Count: " + (inputs[5] + tempInputs[5]).ToString();
            lblFireRatePoint.Text = "Points in Fire Rate: " + (inputs[6] + tempInputs[6]).ToString();
            lblAvailable.Text = "Available Points: " + availablePoints.ToString();

            lblHealth.Text = "Total Health: " + tempValues[0];
            lblDamage.Text = "Total Damage: " + tempValues[1];
            lblSpeed.Text = "Total Speed: " + tempValues[2];
            lblRange.Text = "Total Range " + tempValues[3];
            lblPierce.Text = "Total Pierce: " + tempValues[4];
            lblBCount.Text = "Total Bullet Count: " + tempValues[5];
            lblFireRate.Text = "Total Fire Rate: " + tempValues[6];
        }

        public void displayCosts()
        {
            lblCostHealth.Text = "Cost: " + costs[0].ToString();
            lblCostDamage.Text = "Cost: " + costs[1].ToString();
            lblCostSpeed.Text = "Cost: " + costs[2].ToString();
            lblCostRange.Text = "Cost: " + costs[3].ToString();
            lblCostPierce.Text = "Cost: " + costs[4].ToString();
            lblCostBCount.Text = "Cost: " + costs[5].ToString();
            lblCostFireRate.Text = "Cost: " + costs[6].ToString();
        }

        public void updateButtons()
        {
            // I apologize for this, I could put it into an array but I don't think it would be worth it
            btnPlusHealth.Enabled = availablePoints >= costs[0];
            btnMinusHealth.Enabled = tempInputs[0] > 0;
            btnPlusDamage.Enabled = availablePoints >= costs[1];
            btnMinusDamage.Enabled = tempInputs[1] > 0;
            btnPlusSpeed.Enabled = availablePoints >= costs[2];
            btnMinusSpeed.Enabled = tempInputs[2] > 0;
            btnPlusRange.Enabled = availablePoints >= costs[3];
            btnMinusRange.Enabled = tempInputs[3] > 0;
            btnPlusPierce.Enabled = availablePoints >= costs[4];
            btnMinusPierce.Enabled = tempInputs[4] > 0;
            btnPlusBCount.Enabled = availablePoints >= costs[5];
            btnMinusBCount.Enabled = tempInputs[5] > 0;
            btnPlusFireRate.Enabled = availablePoints >= costs[6];
            btnMinusFireRate.Enabled = tempInputs[6] > 0;
        }

        private void calculateTempFinals()
        {
            updateValues();
            // Keep values[0] as the base max health, and apply skill point modifications.
            tempValues[0] = values[0] + (20 * (tempInputs[0]));

            if (tempInputs[1] + inputs[1] <= 20)
                tempValues[1] = values[1] + (tempInputs[1]);
            else
                tempValues[1] = (int)(values[1] + 10 + ((tempInputs[1]) - 10) * 0.25);

            tempValues[2] = values[2] + (0.1 * (tempInputs[2]));
            tempValues[3] = values[3] + (50 * (tempInputs[3]));
            tempValues[4] = values[4] + (1 * (tempInputs[4]));
            tempValues[5] = values[5] + (1 * (tempInputs[5]));
            tempValues[6] = values[6] * (1 - 0.05 * (tempInputs[6]));
        }

        private void finalizeValues()
        {
            game.plr.playerHealth += (int)tempValues[0] - game.plr.playerMaxHealth;
            game.plr.playerMaxHealth = (int)tempValues[0];
            game.plr.damage = (int)tempValues[1];
            game.plr.acceleration = tempValues[2];
            game.plr.bulletRange = (int)tempValues[3];
            game.plr.pierce = (int)tempValues[4];
            game.plr.bulletCount = (int)tempValues[5];
            game.plr.fireRate = (int)tempValues[6];

            game.plr.pointsInHealth = inputs[0] + tempInputs[0];
            game.plr.pointsInDamage = inputs[1] + tempInputs[1];
            game.plr.pointsInSpeed = inputs[2] + tempInputs[2];
            game.plr.pointsInBulletRange = inputs[3] + tempInputs[3];
            game.plr.pointsInPierce = inputs[4] + tempInputs[4];
            game.plr.pointsInBulletCount = inputs[5] + tempInputs[5];
            game.plr.pointsInFireRate = inputs[6] + tempInputs[6];

            game.plr.skillPoints = availablePoints;

            game.lblHp.Text = "Health: " + game.plr.playerHealth.ToString() + " / " + game.plr.playerMaxHealth.ToString();
        }

        public void updateText()
        {
            calculateTempFinals();
            displayValues();
            updateButtons();
        }

        private void btnPlusHealth_Click(object sender, EventArgs e)
        {
            addPoints(0);
        }

        private void btnMinusHealth_Click(object sender, EventArgs e)
        {
            subtractPoints(0);
        }

        private void btnPlusDamage_Click(object sender, EventArgs e)
        {
            addPoints(1);
        }

        private void btnMinusDamage_Click(object sender, EventArgs e)
        {
            subtractPoints(1);
        }

        private void btnPlusSpeed_Click(object sender, EventArgs e)
        {
            addPoints(2);
        }

        private void btnMinusSpeed_Click(object sender, EventArgs e)
        {
            subtractPoints(2);
        }

        private void btnPlusPierce_Click(object sender, EventArgs e)
        {
            addPoints(4);
        }

        private void btnMinusPierce_Click(object sender, EventArgs e)
        {
            subtractPoints(4);
        }
        private void btnPlusRange_Click(object sender, EventArgs e)
        {
            addPoints(3);
        }
        private void btnMinusRange_Click(object sender, EventArgs e)
        {
            subtractPoints(3);
        }

        private void btnPlusBCount_Click(object sender, EventArgs e)
        {
            addPoints(5);
        }

        private void btnMinusBCount_Click(object sender, EventArgs e)
        {
            subtractPoints(5);
        }

        private void btnPlusFireRate_Click(object sender, EventArgs e)
        {
            addPoints(6);
        }

        private void btnMinusFireRate_Click(object sender, EventArgs e)
        {
            subtractPoints(6);
        }

        private void addPoints(int index)
        {
            tempInputs[index]++;
            availablePoints -= costs[index];
            updateText();

            // Corrected the call to PlayAudio by qualifying it with the class name 'frmGame'  
            game.mixer.AddMixerInput(new CachedSoundSampleProvider(game.cachedSounds[5]));
        }

        private void subtractPoints(int index)
        {
            tempInputs[index]--;
            availablePoints += costs[index];
            updateText();

            // Corrected the call to PlayAudio by qualifying it with the class name 'frmGame'  
            game.mixer.AddMixerInput(new CachedSoundSampleProvider(game.cachedSounds[6]));
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            finalizeValues();

            game.paused = false;
            game.showSkillMenu();
            game.mixer.AddMixerInput(new CachedSoundSampleProvider(game.cachedSounds[5]));
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Are you sure you want to exit?", "Exit", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                Environment.Exit(0);
            }
        }

        private void SkillControls_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                game.paused = !game.paused;
                game.showSkillMenu();
            }
        }
    }
}
