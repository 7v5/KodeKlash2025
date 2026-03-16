namespace _2DMovement
{
    partial class DeathScreen
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DeathScreen));
            this.picExit = new System.Windows.Forms.PictureBox();
            this.picMainMenu = new System.Windows.Forms.PictureBox();
            this.lblLevel = new System.Windows.Forms.Label();
            this.lblKilled = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picExit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMainMenu)).BeginInit();
            this.SuspendLayout();
            // 
            // picExit
            // 
            this.picExit.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picExit.BackColor = System.Drawing.Color.Transparent;
            this.picExit.BackgroundImage = global::_2DMovement.Properties.Resources.exitButton;
            this.picExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picExit.Location = new System.Drawing.Point(843, 766);
            this.picExit.Name = "picExit";
            this.picExit.Size = new System.Drawing.Size(246, 76);
            this.picExit.TabIndex = 14;
            this.picExit.TabStop = false;
            this.picExit.Click += new System.EventHandler(this.picExit_Click);
            // 
            // picMainMenu
            // 
            this.picMainMenu.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picMainMenu.BackColor = System.Drawing.Color.Transparent;
            this.picMainMenu.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("picMainMenu.BackgroundImage")));
            this.picMainMenu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picMainMenu.Location = new System.Drawing.Point(843, 684);
            this.picMainMenu.Name = "picMainMenu";
            this.picMainMenu.Size = new System.Drawing.Size(246, 76);
            this.picMainMenu.TabIndex = 13;
            this.picMainMenu.TabStop = false;
            this.picMainMenu.Click += new System.EventHandler(this.picMainMenu_Click);
            // 
            // lblLevel
            // 
            this.lblLevel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblLevel.BackColor = System.Drawing.Color.Transparent;
            this.lblLevel.Font = new System.Drawing.Font("Bradley Hand ITC", 32F);
            this.lblLevel.ForeColor = System.Drawing.Color.White;
            this.lblLevel.Image = global::_2DMovement.Properties.Resources.finalLevel;
            this.lblLevel.Location = new System.Drawing.Point(844, 339);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Size = new System.Drawing.Size(246, 108);
            this.lblLevel.TabIndex = 3;
            this.lblLevel.Text = "Final Level:\r\n0";
            this.lblLevel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblKilled
            // 
            this.lblKilled.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblKilled.AutoSize = true;
            this.lblKilled.BackColor = System.Drawing.Color.Transparent;
            this.lblKilled.Font = new System.Drawing.Font("Bradley Hand ITC", 32F);
            this.lblKilled.ForeColor = System.Drawing.Color.White;
            this.lblKilled.Image = global::_2DMovement.Properties.Resources.zombieKilled;
            this.lblKilled.Location = new System.Drawing.Point(809, 568);
            this.lblKilled.Name = "lblKilled";
            this.lblKilled.Size = new System.Drawing.Size(314, 108);
            this.lblKilled.TabIndex = 2;
            this.lblKilled.Text = "Zombies Killed:\r\n0";
            this.lblKilled.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblScore
            // 
            this.lblScore.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblScore.BackColor = System.Drawing.Color.Transparent;
            this.lblScore.Font = new System.Drawing.Font("Bradley Hand ITC", 32F);
            this.lblScore.ForeColor = System.Drawing.Color.White;
            this.lblScore.Image = global::_2DMovement.Properties.Resources.finalScore;
            this.lblScore.Location = new System.Drawing.Point(825, 457);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(275, 102);
            this.lblScore.TabIndex = 1;
            this.lblScore.Text = "Final Score:\r\n0";
            this.lblScore.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Bradley Hand ITC", 64F);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Image = global::_2DMovement.Properties.Resources.youDied;
            this.label1.Location = new System.Drawing.Point(767, 223);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(391, 107);
            this.label1.TabIndex = 0;
            this.label1.Text = "You Died!";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // DeathScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.BackgroundImage = global::_2DMovement.Properties.Resources.deathBackgroundFINAL;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Controls.Add(this.picExit);
            this.Controls.Add(this.picMainMenu);
            this.Controls.Add(this.lblLevel);
            this.Controls.Add(this.lblKilled);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.label1);
            this.Name = "DeathScreen";
            this.Size = new System.Drawing.Size(1920, 1080);
            ((System.ComponentModel.ISupportInitialize)(this.picExit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMainMenu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblKilled;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.PictureBox picMainMenu;
        private System.Windows.Forms.PictureBox picExit;
    }
}
