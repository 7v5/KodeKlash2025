namespace _2DMovement
{
    partial class frmGame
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGame));
            this.tmrMovement = new System.Windows.Forms.Timer(this.components);
            this.picPause = new System.Windows.Forms.PictureBox();
            this.lblExp = new System.Windows.Forms.Label();
            this.lblLevel = new System.Windows.Forms.Label();
            this.lblHealth = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.picDmgPower = new System.Windows.Forms.PictureBox();
            this.picRatePower = new System.Windows.Forms.PictureBox();
            this.picBulletPower = new System.Windows.Forms.PictureBox();
            this.lblDurDmg = new System.Windows.Forms.Label();
            this.lblDurRate = new System.Windows.Forms.Label();
            this.lblDurBullet = new System.Windows.Forms.Label();
            this.picNotification = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picPause)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDmgPower)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRatePower)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBulletPower)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picNotification)).BeginInit();
            this.SuspendLayout();
            // 
            // tmrMovement
            // 
            this.tmrMovement.Interval = 17;
            this.tmrMovement.Tick += new System.EventHandler(this.tmrMovement_Tick);
            // 
            // picPause
            // 
            this.picPause.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.picPause.BackColor = System.Drawing.Color.Transparent;
            this.picPause.BackgroundImage = global::_2DMovement.Properties.Resources.pauseButton;
            this.picPause.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picPause.Location = new System.Drawing.Point(483, 9);
            this.picPause.Name = "picPause";
            this.picPause.Size = new System.Drawing.Size(53, 46);
            this.picPause.TabIndex = 18;
            this.picPause.TabStop = false;
            this.picPause.Tag = "ui";
            this.picPause.Click += new System.EventHandler(this.picPause_Click);
            // 
            // lblExp
            // 
            this.lblExp.AutoSize = true;
            this.lblExp.BackColor = System.Drawing.Color.Transparent;
            this.lblExp.Font = new System.Drawing.Font("Bradley Hand ITC", 16F, System.Drawing.FontStyle.Bold);
            this.lblExp.ForeColor = System.Drawing.Color.White;
            this.lblExp.Image = ((System.Drawing.Image)(resources.GetObject("lblExp.Image")));
            this.lblExp.Location = new System.Drawing.Point(12, 65);
            this.lblExp.Name = "lblExp";
            this.lblExp.Size = new System.Drawing.Size(111, 28);
            this.lblExp.TabIndex = 16;
            this.lblExp.Tag = "ui";
            this.lblExp.Text = "Exp: 0 / 3";
            // 
            // lblLevel
            // 
            this.lblLevel.AutoSize = true;
            this.lblLevel.BackColor = System.Drawing.Color.Transparent;
            this.lblLevel.Font = new System.Drawing.Font("Bradley Hand ITC", 16F, System.Drawing.FontStyle.Bold);
            this.lblLevel.ForeColor = System.Drawing.Color.White;
            this.lblLevel.Image = ((System.Drawing.Image)(resources.GetObject("lblLevel.Image")));
            this.lblLevel.Location = new System.Drawing.Point(12, 37);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Size = new System.Drawing.Size(63, 28);
            this.lblLevel.TabIndex = 15;
            this.lblLevel.Tag = "ui";
            this.lblLevel.Text = "Lv: 1";
            // 
            // lblHealth
            // 
            this.lblHealth.AutoSize = true;
            this.lblHealth.BackColor = System.Drawing.Color.Transparent;
            this.lblHealth.Font = new System.Drawing.Font("Bradley Hand ITC", 16F, System.Drawing.FontStyle.Bold);
            this.lblHealth.ForeColor = System.Drawing.Color.White;
            this.lblHealth.Image = ((System.Drawing.Image)(resources.GetObject("lblHealth.Image")));
            this.lblHealth.Location = new System.Drawing.Point(12, 9);
            this.lblHealth.Name = "lblHealth";
            this.lblHealth.Size = new System.Drawing.Size(130, 28);
            this.lblHealth.TabIndex = 14;
            this.lblHealth.Tag = "ui";
            this.lblHealth.Text = "Health: 100";
            // 
            // lblScore
            // 
            this.lblScore.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblScore.AutoSize = true;
            this.lblScore.BackColor = System.Drawing.Color.Transparent;
            this.lblScore.Font = new System.Drawing.Font("Bradley Hand ITC", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScore.ForeColor = System.Drawing.Color.White;
            this.lblScore.Image = ((System.Drawing.Image)(resources.GetObject("lblScore.Image")));
            this.lblScore.Location = new System.Drawing.Point(922, 9);
            this.lblScore.Name = "lblScore";
            this.lblScore.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblScore.Size = new System.Drawing.Size(78, 26);
            this.lblScore.TabIndex = 13;
            this.lblScore.Tag = "ui";
            this.lblScore.Text = "Score: ";
            this.lblScore.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // picDmgPower
            // 
            this.picDmgPower.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.picDmgPower.BackColor = System.Drawing.Color.Transparent;
            this.picDmgPower.BackgroundImage = global::_2DMovement.Properties.Resources.doubleDamage;
            this.picDmgPower.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picDmgPower.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picDmgPower.Location = new System.Drawing.Point(925, 41);
            this.picDmgPower.Name = "picDmgPower";
            this.picDmgPower.Size = new System.Drawing.Size(25, 25);
            this.picDmgPower.TabIndex = 19;
            this.picDmgPower.TabStop = false;
            this.picDmgPower.Tag = "powerUI";
            this.picDmgPower.Visible = false;
            // 
            // picRatePower
            // 
            this.picRatePower.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.picRatePower.BackColor = System.Drawing.Color.Transparent;
            this.picRatePower.BackgroundImage = global::_2DMovement.Properties.Resources.doubleFireRate2;
            this.picRatePower.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picRatePower.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picRatePower.Location = new System.Drawing.Point(925, 85);
            this.picRatePower.Name = "picRatePower";
            this.picRatePower.Size = new System.Drawing.Size(25, 25);
            this.picRatePower.TabIndex = 20;
            this.picRatePower.TabStop = false;
            this.picRatePower.Tag = "powerUI";
            this.picRatePower.Visible = false;
            // 
            // picBulletPower
            // 
            this.picBulletPower.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.picBulletPower.BackColor = System.Drawing.Color.Transparent;
            this.picBulletPower.BackgroundImage = global::_2DMovement.Properties.Resources.bulletPowerup;
            this.picBulletPower.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picBulletPower.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picBulletPower.Location = new System.Drawing.Point(925, 133);
            this.picBulletPower.Name = "picBulletPower";
            this.picBulletPower.Size = new System.Drawing.Size(25, 25);
            this.picBulletPower.TabIndex = 21;
            this.picBulletPower.TabStop = false;
            this.picBulletPower.Tag = "powerUI";
            this.picBulletPower.Visible = false;
            // 
            // lblDurDmg
            // 
            this.lblDurDmg.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblDurDmg.AutoSize = true;
            this.lblDurDmg.BackColor = System.Drawing.Color.Transparent;
            this.lblDurDmg.Font = new System.Drawing.Font("Bradley Hand ITC", 10F, System.Drawing.FontStyle.Bold);
            this.lblDurDmg.ForeColor = System.Drawing.Color.White;
            this.lblDurDmg.Image = ((System.Drawing.Image)(resources.GetObject("lblDurDmg.Image")));
            this.lblDurDmg.Location = new System.Drawing.Point(922, 69);
            this.lblDurDmg.Name = "lblDurDmg";
            this.lblDurDmg.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblDurDmg.Size = new System.Drawing.Size(78, 18);
            this.lblDurDmg.TabIndex = 22;
            this.lblDurDmg.Tag = "powerUI";
            this.lblDurDmg.Text = "0 Seconds";
            this.lblDurDmg.Visible = false;
            // 
            // lblDurRate
            // 
            this.lblDurRate.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblDurRate.AutoSize = true;
            this.lblDurRate.BackColor = System.Drawing.Color.Transparent;
            this.lblDurRate.Font = new System.Drawing.Font("Bradley Hand ITC", 10F, System.Drawing.FontStyle.Bold);
            this.lblDurRate.ForeColor = System.Drawing.Color.White;
            this.lblDurRate.Image = ((System.Drawing.Image)(resources.GetObject("lblDurRate.Image")));
            this.lblDurRate.Location = new System.Drawing.Point(922, 113);
            this.lblDurRate.Name = "lblDurRate";
            this.lblDurRate.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblDurRate.Size = new System.Drawing.Size(78, 18);
            this.lblDurRate.TabIndex = 23;
            this.lblDurRate.Tag = "powerUI";
            this.lblDurRate.Text = "0 Seconds";
            this.lblDurRate.Visible = false;
            // 
            // lblDurBullet
            // 
            this.lblDurBullet.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblDurBullet.AutoSize = true;
            this.lblDurBullet.BackColor = System.Drawing.Color.Transparent;
            this.lblDurBullet.Font = new System.Drawing.Font("Bradley Hand ITC", 10F, System.Drawing.FontStyle.Bold);
            this.lblDurBullet.ForeColor = System.Drawing.Color.White;
            this.lblDurBullet.Image = ((System.Drawing.Image)(resources.GetObject("lblDurBullet.Image")));
            this.lblDurBullet.Location = new System.Drawing.Point(922, 161);
            this.lblDurBullet.Name = "lblDurBullet";
            this.lblDurBullet.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblDurBullet.Size = new System.Drawing.Size(78, 18);
            this.lblDurBullet.TabIndex = 24;
            this.lblDurBullet.Tag = "powerUI";
            this.lblDurBullet.Text = "0 Seconds";
            this.lblDurBullet.Visible = false;
            // 
            // picNotification
            // 
            this.picNotification.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.picNotification.BackColor = System.Drawing.Color.Transparent;
            this.picNotification.BackgroundImage = global::_2DMovement.Properties.Resources.notificationExclamation;
            this.picNotification.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picNotification.Location = new System.Drawing.Point(526, 9);
            this.picNotification.Name = "picNotification";
            this.picNotification.Size = new System.Drawing.Size(25, 25);
            this.picNotification.TabIndex = 25;
            this.picNotification.TabStop = false;
            this.picNotification.Tag = "ui";
            // 
            // frmGame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = global::_2DMovement.Properties.Resources.leafTexture;
            this.ClientSize = new System.Drawing.Size(1012, 570);
            this.Controls.Add(this.picNotification);
            this.Controls.Add(this.lblDurBullet);
            this.Controls.Add(this.lblDurRate);
            this.Controls.Add(this.lblDurDmg);
            this.Controls.Add(this.picBulletPower);
            this.Controls.Add(this.picRatePower);
            this.Controls.Add(this.picDmgPower);
            this.Controls.Add(this.picPause);
            this.Controls.Add(this.lblExp);
            this.Controls.Add(this.lblLevel);
            this.Controls.Add(this.lblHealth);
            this.Controls.Add(this.lblScore);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmGame";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Game";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmGame_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.SizeChanged += new System.EventHandler(this.Form1_SizeChanged);
            ((System.ComponentModel.ISupportInitialize)(this.picPause)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDmgPower)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRatePower)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBulletPower)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picNotification)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer tmrMovement;
        private System.Windows.Forms.PictureBox picPause;
        private System.Windows.Forms.Label lblExp;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.Label lblHealth;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.PictureBox picDmgPower;
        private System.Windows.Forms.PictureBox picRatePower;
        private System.Windows.Forms.PictureBox picBulletPower;
        private System.Windows.Forms.Label lblDurDmg;
        private System.Windows.Forms.Label lblDurRate;
        private System.Windows.Forms.Label lblDurBullet;
        private System.Windows.Forms.PictureBox picNotification;
    }
}

