// Elijah Hunter
// 4/28/2025
// Top-Down Zombie Shooter
// (I don't want to be mean to Dom but he has not written a single line of code, he did try to do some art but I ended up using my sister's instead.)
// (Don't be too harsh on the first year but he literally has not done a single thing for this project.)

using _2DMovement;
using _2DMovement.Properties;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Numerics;
using System.IO.Pipes;
using System.Reflection.Emit;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Drawing.Imaging;
using System.Security.Policy;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Media;
using System.IO;
using System.Windows.Media;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace _2DMovement
{
    public partial class frmGame : Form
    {
        public frmGame()
        {
            InitializeComponent();
            mainMenu = new frmMainMenu();
        }

        public System.Windows.Forms.Label lblHp;
        public PictureBox picNotif;

        // Holds the image of the player
        public frmMainMenu mainMenu;

        // Borders of the form
        public static int boundX;
        public static int boundY;

        // FPS Related Objects
        Stopwatch stopwatch = new Stopwatch();
        public int frameCount = 0;
        public double elapsedSeconds = 0;
        public double fps = 0;

        // Random Number Generator (It's global so that the seed doesn't change)
        public Random randomGenerator = new Random();

        // The player object!
        public Player plr;
        // Contains information about every enemy on the form
        public List<Enemy> enemies = new List<Enemy>();
        // Contains information about every bullet on the form
        public List<Bullet> bullets = new List<Bullet>();
        // Contains information about every obstacle on the form
        public List<Obstacle> obstacles = new List<Obstacle>();

        // The max amount of enemies on screen
        public int enemyCap = 5;

        // Ensures the player can't be hit multiple times in a short time span
        public bool damageCooldown = false;
        // Checks when the last time the player was damaged
        public DateTime lastDamageTime = DateTime.MinValue;

        // Holds how many zombies the player killed
        public int killCount = 0;
        // Holds how long the player survived
        public int seconds = 0;

        // Determines if the game is paused or not
        public bool paused = false;

        // Where everything is drawn
        public GamePanel pnlGame;
        // Where skill points can be allocated
        public SkillControls skillControls;
        public DeathScreen deathControl;
        // Holds the skill control
        // DoubleBufferedPanel is to prevent flickering, it was found on StackOverflow
        public DoubleBufferedPanel skillPanel;
        public DoubleBufferedPanel deathPanel;

        // Holds all of the power ups both on the field and currently active
        public List<PowerUp> powerUps = new List<PowerUp>();

        // Determines if a boss has beeen spawned this level or not (That way multiple bosses won't spawn at the same time, unless they just never kill the first one)
        public bool bossSpawned = false;

        // Stack Overflow was used to discover the Naudio package, and was used to learn how to play audios with Naudio, although I wrote this
        private double currentSongTime = 0;
        private double currentSongLength = 0;
        private int currentSong = 0;
        private UnmanagedMemoryStream[] songs = { Resources.bgm, Resources.bgm1, Resources.bgm2, Resources.bgm3, Resources.bgm4 };

        // Stack Overflow
        public MixingSampleProvider mixer = new MixingSampleProvider(WaveFormat.CreateIeeeFloatWaveFormat(44100, 2));
        // Stack Overflow, I understand what this does but it's very confusing..
        public CachedSound[] cachedSounds = new CachedSound[7];

        private WaveOutEvent bgmSound;
        public AudioFileReader bgmReader;
        public AudioFileReader shootReader;
        public AudioFileReader hitReader;
        public AudioFileReader levelReader;
        public AudioFileReader loseReader;
        public AudioFileReader powerReader;


        private void InitializeCachedSounds()
        {
            UnmanagedMemoryStream[] resources = { null, Resources.playerHit2, Resources.levelup2, Resources.powerUp2, Resources.lose2, Resources.skillPlus, Resources.skillMinus };
            string[] paths = { null, "playerHit2.wav", "levelup2.wav", "powerUp2.wav", "lose2.wav", "skillPlus.wav", "skillMinus.wav" };

            for (int i = 0; i < cachedSounds.Length; i++)
            {
                string pathToUse = "";
                if (i == 0)
                {
                    switch (plr.weaponType)
                    {
                        case 0:
                            pathToUse = Path.Combine(Path.GetTempPath(), "ar.wav");
                            resources[i] = Resources.ar;
                            break;
                        case 1:
                            pathToUse = Path.Combine(Path.GetTempPath(), "shotgun.wav");
                            resources[i] = Resources.shotgun;
                            break;
                        case 2:
                            pathToUse = Path.Combine(Path.GetTempPath(), "sniper2.wav");
                            resources[i] = Resources.sniper;
                            break;
                    }
                }
                else
                {
                    pathToUse = Path.Combine(Path.GetTempPath(), paths[i]);
                }
                if (!File.Exists(pathToUse))
                {
                    using (var fs = new FileStream(pathToUse, FileMode.Create, FileAccess.Write))
                    {
                        resources[i].Seek(0, SeekOrigin.Begin);
                        resources[i].CopyTo(fs);
                    }
                }
                cachedSounds[i] = new CachedSound(pathToUse);
            }

            // Initialize the mixer and output device if not already done
            mixer = new MixingSampleProvider(WaveFormat.CreateIeeeFloatWaveFormat(44100, 2));
            mixer.ReadFully = true;
            var sfxOutput = new WaveOutEvent();
            sfxOutput.Init(mixer);
            sfxOutput.Play();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            // Double buffer prevents flickering
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            // Creates the game panel that has everything rendered onto
            pnlGame = new GamePanel(this);
            // Creates the skill controls that allow the player to allocate skill points
            skillControls = new SkillControls(this);
            picNotif = picNotification;

            // Starts the game
            startGame();
            // Start tracking fps
            stopwatch.Start();
        }

        private void setBounds()
        {
            boundX = this.Width;
            boundY = this.Height;
        }

        private void createSecondaryPanels()
        {
            // Sets references to these objects inside of the panel
            pnlGame.bullets = this.bullets;
            pnlGame.plr = this.plr;
            pnlGame.enemies = this.enemies;
            pnlGame.obstacles = this.obstacles;
            pnlGame.powerUps = this.powerUps;
            // Puts the panel at a specific location and size
            pnlGame.Location = new Point(0, 0);
            pnlGame.Size = this.ClientSize;
            pnlGame.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlGame.Focus();
            // Adds the panel to the form
            this.Controls.Add(pnlGame);
            // Adds the events to the panel
            pnlGame.KeyDown += pnlGame.pnlGame_KeyDown;
            pnlGame.KeyUp += pnlGame.pnlGame_KeyUp;
            pnlGame.MouseUp += pnlGame.pnlGame_MouseUp;
            pnlGame.MouseDown += pnlGame.pnlGame_MouseDown;
            // Creates and sets various attributes for the skill allocation panel
            skillPanel = new DoubleBufferedPanel();
            skillControls.Dock = DockStyle.Fill;
            skillPanel.Location = new Point(0, 0);
            skillPanel.Size = skillControls.Size;
            centerSkillPanel();
            skillPanel.Controls.Clear();
            // Adds the UserControl skillControls into the panel
            skillPanel.Controls.Add(skillControls);
            // Makes the panel invisible at the start of the game
            skillPanel.Visible = false;
            skillPanel.Enabled = false;
            // Adds the panel to the form
            this.Controls.Add(skillPanel);
            // Puts the skill allocation panel at the front so that it renders ontop of the game panel
            skillPanel.BringToFront();
            
            // Creates and sets various attributes for the death screen panel
            deathPanel = new DoubleBufferedPanel();
            deathControl = new DeathScreen(mainMenu, this);
            pnlGame.Location = new Point(0, 0);
            pnlGame.Size = this.ClientSize;
            pnlGame.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            centerDeathPanel();
            deathPanel.Controls.Clear();
            // Adds the UserControl deathControl into the panel
            deathPanel.Controls.Add(deathControl);
            // Makes the death screen invisible
            deathPanel.Visible = false;
            deathPanel.Enabled = false;
            // Adds the death screen to the form
            this.Controls.Add(deathPanel);
            // Bring it to the front inorder to render it ontop of everything
            deathPanel.BringToFront();
        }


        public void startGame()
        {
            // Find the bounds of the screen
            setBounds();

            for (int i = 0; i < pnlGame.heldKeys.Length; i++)
                pnlGame.heldKeys[i] = false;
            // Creates the player
            plr = new Player(100, frmArmoury.type);

            this.WindowState = FormWindowState.Maximized;
            generateBorderObstacles();

            plr.moveToCenter();

            generateObstacles();

            // Generates enemies up until the max enemy cap
            for (int i = 0; i < 5; i++)
            {
                enemies.Add(new Enemy(new Size(50, 50), generateLocation(), false, calculateEnemyHealth(), calculateEnemyDamage()));
            }

            foreach (Control ctr in this.Controls)
            {
                ctr.Visible = true;
            }

            createSecondaryPanels();

            pnlGame.BackgroundImage = Resources.leafTexture;

            this.ActiveControl = pnlGame;
            pnlGame.Focus();

            lblHp = lblHealth;

            updatePlayerInfoLabels();
            tmrMovement.Enabled = true;

            foreach (Control ctr in this.Controls)
            {
                if (ctr.Tag == "powerUI")
                    ctr.Visible = false;
            }

            InitializeCachedSounds();

            currentSong = randomGenerator.Next(0, songs.Length);
            PlayMusic(songs[currentSong], ref bgmSound, ref bgmReader);
            currentSongTime = bgmReader.CurrentTime.TotalSeconds;
            currentSongLength = bgmReader.TotalTime.TotalSeconds;
        }

        private void playNewSong()
        {
            currentSong++;
            if (currentSong >= songs.Length)
                currentSong = 0;
            PlayMusic(songs[currentSong], ref bgmSound, ref bgmReader);
            currentSongTime = bgmReader.CurrentTime.TotalSeconds;
            currentSongLength = bgmReader.TotalTime.TotalSeconds;
        }

        private void checkSongEnded()
        {
            if (bgmReader == null)
                return;
            currentSongTime = bgmReader.CurrentTime.TotalSeconds;
            if (currentSongTime >= currentSongLength-1)
            {
                playNewSong();
            }
        }

        // This is stack overflow (although slightly altered)
        public void PlayMusic(UnmanagedMemoryStream resourceStream, ref WaveOutEvent waveOut, ref AudioFileReader audioFileReader)
        {
            resourceStream.Seek(0, SeekOrigin.Begin);
            // Dispose previous playback if needed  
            if (waveOut != null)
            {
                waveOut.Stop();
                waveOut.Dispose();
                waveOut = null;
            }
            if (audioFileReader != null)
            {
                audioFileReader.Dispose();
                audioFileReader = null;
            }

            // Create a temporary file from the UnmanagedMemoryStream  
            string tempFilePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".wav");
            using (var fileStream = new FileStream(tempFilePath, FileMode.Create, FileAccess.Write))
            {
                resourceStream.CopyTo(fileStream);
            }

            // Create the audio file reader and output device
            audioFileReader = new AudioFileReader(tempFilePath);
            waveOut = new WaveOutEvent();
            waveOut.Volume = 1f;
            waveOut.Init(audioFileReader);
            waveOut.Play();
        }

        // This is stack overflow
        public void PlayAudio(UnmanagedMemoryStream resourceStream, ref WaveOutEvent waveOut, ref AudioFileReader audioFileReader)
        {
            if (waveOut != null)
            {
                waveOut.Stop();
                waveOut.Dispose();
                waveOut = null;
            }
            if (audioFileReader != null)
            {
                audioFileReader.Dispose();
                audioFileReader = null;
            }

            // Create a temporary file from the UnmanagedMemoryStream  
            string tempFilePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".wav");
            using (var fileStream = new FileStream(tempFilePath, FileMode.Create, FileAccess.Write))
            {
                resourceStream.CopyTo(fileStream);
            }

            // Create the audio file reader and output device  
            audioFileReader = new AudioFileReader(tempFilePath);
            waveOut = new WaveOutEvent();
            waveOut.Volume = 1f;
            waveOut.Init(mixer);
            waveOut.Play();
        }

        private void updatePlayerInfoLabels()
        {
            lblExp.Text = "Exp: " + plr.exp.ToString() + " / " + plr.requiredExp.ToString();
            lblLevel.Text = "Lv: " + plr.level.ToString();
            lblHealth.Text = "Health: " + plr.playerHealth.ToString() + " / " + plr.playerMaxHealth.ToString();
        }

        private void generateObstacles()
        {
            Bitmap[] images = { Resources.rock, Resources.treeFinal, Resources.unBerryBush, Resources.berryBush };
            for (int i = 0; i < 10; i++)
            {
                int rand = randomGenerator.Next(0, images.Length);
                obstacles.Add(new Obstacle(generateLocation(), images[rand].Size, images[rand]));
            }
        }

        private Point generateLocation()
        {
            // Generate a random position
            int xPos = randomGenerator.Next(0, boundX);
            int yPos = randomGenerator.Next(0, boundY);

            // Find the center of the player
            double circleCenterX = (plr.colliderPlr.X + (plr.colliderPlr.Width / 2));
            double circleCenterY = (plr.colliderPlr.Y + (plr.colliderPlr.Height / 2));
            // Define the radius of the circle around the player
            double radius = 250;

            // Find the distance between the randomly generated position and the center of the player
            double distanceX = xPos - circleCenterX;
            double distanceY = yPos - circleCenterY;

            // Finds the distance (uses the same pythagorean theorem found in my EnemyCollision method)
            double distance = Math.Sqrt((distanceX * distanceX) + (distanceY * distanceY));

            // If the distance is less than the radius, generate a new position and re-calculate everything
            while (distance <= radius)
            {
                // Generate a new position
                xPos = randomGenerator.Next(0, boundX);
                yPos = randomGenerator.Next(0, boundY);

                // Calculate the new distance from the center
                distanceX = xPos - circleCenterX;
                distanceY = yPos - circleCenterY;

                // Calculate the new distance using the pythagorean theorem
                distance = Math.Sqrt((distanceX * distanceX) + (distanceY * distanceY));
            }


            Rectangle tempCollider = new Rectangle(xPos, yPos, 25, 25);
            foreach (Obstacle obs in obstacles)
            {
                while (tempCollider.IntersectsWith(obs.hitBox))
                {
                    xPos = randomGenerator.Next(0, boundX);
                    yPos = randomGenerator.Next(0, boundY);
                    tempCollider = new Rectangle(xPos, yPos, 25, 25);
                }
            }

            return new Point(xPos, yPos);

        }

        public void generatePowerUp()
        {
            // 50% Chance to spawn heals
            // 20% Chance to spawn damage
            // 20% Chance to spawn fire rate
            // 10% Chance to spawn double bullet count

            int type = randomGenerator.Next(0,100);
            Size sz = new Size(35, 35);
            if (type < 50)
            {
                powerUps.Add(new PowerUp(3, new Rectangle(generateLocation(), sz), Resources.heal, 0));
            } else if (type < 70)
            {
                powerUps.Add(new PowerUp(0, new Rectangle(generateLocation(), sz), Resources.doubleDamage, 30));
            } else if (type < 90)
            {
                powerUps.Add(new PowerUp(1, new Rectangle(generateLocation(), sz), Resources.doubleFireRate2, 30));
            } else
            {
                powerUps.Add(new PowerUp(2, new Rectangle(generateLocation(), sz), Resources.bulletPowerup, 30));
            }
            
        }

        private void checkPlayerToEnemyCollision()
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                {
                    if (enemies[i].hitBox.IntersectsWith(plr.colliderPlr) && !damageCooldown)
                    {
                        plr.playerHealth -= enemies[i].damage;
                        mixer.AddMixerInput(new CachedSoundSampleProvider(cachedSounds[1]));
                        
                        if (plr.playerHealth <= 0)
                        {
                            mixer.AddMixerInput(new CachedSoundSampleProvider(cachedSounds[4]));
                            bgmSound.Stop();
                            deathScreen();
                        }
                        else
                        {
                            lblHealth.Text = "Health: " + plr.playerHealth.ToString() + " / " + plr.playerMaxHealth.ToString();
                            damageCooldown = true;
                        }
                    }
                }
            }
        }

        private void deathScreen()
        {
            paused = true;

            foreach(Control ctr in this.Controls)
            {
                if (ctr.Tag == "ui" || ctr.Tag == "powerUI")
                    ctr.Visible = false;
            }

            pnlGame.Size = this.ClientSize;

            deathPanel.SuspendLayout();
            deathPanel.Visible = true;
            deathPanel.Enabled = true;
            deathControl.Visible = true;
            deathControl.Enabled = true;
            deathPanel.ResumeLayout();
            deathPanel.Refresh();

            pnlGame.Visible = false;

            deathPanel.Location = new Point(0, 0);
            deathPanel.Size = this.ClientSize;

            deathControl.showDeathScreen(killCount, plr.level, seconds);
            deathPanel.BringToFront();
        }


        private void checkPlayerToObstacleCollision()
        {
            for (int i = 0; i < obstacles.Count; i++)
            {
                if (obstacles[i].hitBox.IntersectsWith(plr.colliderPlr))
                {
                    Rectangle intersection = Rectangle.Intersect(obstacles[i].hitBox, plr.colliderPlr);

                    if (intersection.Width < intersection.Height)
                    {
                        // Horizontal collision — move left or right
                        int playerCenterX = plr.colliderPlr.Left + plr.colliderPlr.Width / 2;
                        int obstacleCenterX = obstacles[i].hitBox.Left + obstacles[i].hitBox.Width / 2;

                        if (playerCenterX < obstacleCenterX)
                        {
                            // Player is on the left
                            plr.colliderPlr.X -= intersection.Width;
                        }
                        else
                        {
                            // Player is on the right
                            plr.colliderPlr.X += intersection.Width;
                        }

                        plr.velocityX = 0;
                    }
                    else
                    {
                        // Vertical collision — move up or down
                        int playerCenterY = plr.colliderPlr.Top + plr.colliderPlr.Height / 2;
                        int obstacleCenterY = obstacles[i].hitBox.Top + obstacles[i].hitBox.Height / 2;

                        if (playerCenterY < obstacleCenterY)
                        {
                            // Player is above
                            plr.colliderPlr.Y -= intersection.Height;
                        }
                        else
                        {
                            // Player is below
                            plr.colliderPlr.Y += intersection.Height;
                        }

                        plr.velocityY = 0;
                    }
                }
            }
        }

        private void PushEnemyToObstacleCollision(Enemy e, Obstacle o)
        {
            Rectangle intersection = Rectangle.Intersect(o.hitBox, e.boundary);

            if (intersection.Width < intersection.Height)
            {
                // Horizontal collision — move left or right
                int enemyCenterX = e.boundary.Left + e.boundary.Width / 2;
                int obstacleCenterX = o.hitBox.Left + o.hitBox.Width / 2;

                if (enemyCenterX < obstacleCenterX)
                {
                    // Enemy is on the left
                    e.boundary.X -= intersection.Width;
                }
                else
                {
                    // Enemy is on the right
                    e.boundary.X += intersection.Width;
                }

                e.velocityX = 0;
            }
            else
            {
                // Vertical collision — move up or down
                int enemyCenterY = e.boundary.Top + e.boundary.Height / 2;
                int obstacleCenterY = o.hitBox.Top + o.hitBox.Height / 2;

                if (enemyCenterY < obstacleCenterY)
                {
                    // Enemy is above
                    e.boundary.Y -= intersection.Height;
                }
                else
                {
                    // Enemy is below
                    e.boundary.Y += intersection.Height;
                }

                e.velocityY = 0;
            }
        }

        private void generateBorderObstacles()
        {
            int thickness = 10;
            Rectangle clientRectangle = this.ClientRectangle;

            obstacles.Clear();

            // Top border
            obstacles.Add(new Obstacle(new Point(clientRectangle.Left, clientRectangle.Top - thickness), new Size(clientRectangle.Width, thickness), Resources.emptyImage));
            // Bottom border
            obstacles.Add(new Obstacle(new Point(clientRectangle.Left, clientRectangle.Bottom + thickness),new Size(clientRectangle.Width, thickness), Resources.emptyImage));
            // Left border
            obstacles.Add(new Obstacle(new Point(clientRectangle.Left - thickness, clientRectangle.Top),new Size(thickness, clientRectangle.Height), Resources.emptyImage));
            // Right border
            obstacles.Add(new Obstacle(new Point(clientRectangle.Right + thickness, clientRectangle.Top),new Size(thickness, clientRectangle.Height), Resources.emptyImage));
        }

        private void tmrMovement_Tick(object sender, EventArgs e)
        {
            if (!paused)
            {
                // A value for each key (parallel to held keys)
                int[] keys = { 0, 1, 2, 3 };
                for (int i = 0; i < keys.Length; i++)
                {
                    // updates the velocity based on which keys are held using a ternary operator
                    plr.updateVelocity(pnlGame.heldKeys[i] ? keys[i] : -1);
                }

                // Applies friction to the player's velocity inorder to slow it down
                plr.applyFriction();
                // Calculates the player's new position after it's velocity is added to it
                plr.updatePosition();
                // Calculates the angle of the player
                plr.updateRotation(this.PointToScreen(plr.colliderPlr.Location), Cursor.Position);

                foreach (Enemy en in enemies)
                {
                    if (!en.dead)
                    {
                        // Calculates the velocity required to track the player
                        en.calculateVelocity(plr.colliderPlr.Location);
                        // Moves the enemies according to their velocity
                        en.moveEnemy(obstacles);
                        // Calculates the angle required to look at the player
                        en.CalculateRotation(this.PointToScreen(plr.colliderPlr.Location), this.PointToScreen(en.hitBox.Location));
                        en.stunCount++;
                        if (en.stunCount >= en.maxStunLength)
                        {
                            en.stunned = false;
                            en.stunCount = 0;
                        }
                    }
                }

                checkEnemyCollision();
                checkPlayerToEnemyCollision();
                checkPlayerToObstacleCollision();

                // If left mouse is held down, shoot a bullet
                if (pnlGame.mouseHeld) createBullet();

                // Check if any bullets are hitting enemies
                checkBulletCollision();

                // Make the dead enemies become slowly invisible (and then eventually delete them)
                decreaseDeadTransparency();

                // Constantly create new enemies to fill the cap
                while (enemies.Count < enemyCap - 1)
                {
                    enemies.Add(new Enemy(new Size(50, 50), generateLocation(), false, calculateEnemyHealth(), calculateEnemyDamage()));
                }

                if (plr.level % 5 == 0 && !bossSpawned && plr.level != 0)
                {
                    enemies.Add(new Enemy(new Size(50, 50), generateLocation(), true, calculateEnemyHealth(), calculateEnemyDamage()));
                    bossSpawned = true;
                }


                enemyCap = Math.Min(500, 5 + (int)(plr.level * 3));

                frameCount++;
                // Counts how many seconds passed since the last tick
                elapsedSeconds = stopwatch.Elapsed.TotalSeconds;

                if ((DateTime.Now - lastDamageTime).TotalSeconds >= 0.4)
                {
                    damageCooldown = false;
                    lastDamageTime = DateTime.Now;
                }

                checkPlayerPowerUpCollision();

                // Checks if it's been atleast one second (because framerate is Frames Per SECOND)
                if (elapsedSeconds >= 1.0)
                {
                    // Calculates the framerate based on how many frames ran over that one second
                    fps = frameCount / elapsedSeconds;
                    // Displays it
                    frameCount = 0;
                    stopwatch.Restart();
                    seconds++;

                    if (seconds % 30 == 0)
                    {
                        List<PowerUp> deadPowers = new List<PowerUp>();
                        foreach (PowerUp pwr in powerUps)
                        {
                            if (!pwr.pickedUp)
                                deadPowers.Add(pwr);
                        }
                        foreach (PowerUp pwr in deadPowers)
                            powerUps.Remove(pwr);

                        generatePowerUp();

                    }

                    List<PowerUp> deadPowerUps = new List<PowerUp>();
                    foreach (PowerUp pwr in powerUps)
                    {
                        if (pwr.pickedUp)
                        {
                            pwr.currentDuration++;
                            if (pwr.currentDuration >= pwr.maxDuration)
                            {
                                pwr.undoPowerUp(plr);
                                deadPowerUps.Add(pwr);
                                displayDuration(pwr, false);
                            }
                            displayTextDuration(pwr);
                        }
                    }

                    foreach (PowerUp pwr in deadPowerUps)
                        powerUps.Remove(pwr);
                    updateExp(false, 1);
                    
                }
                UpdateScore(seconds);
                this.Text = "FPS: " + fps.ToString("F2") + " | " + enemies.Count.ToString() + " Enemies | " + plr.playerHealth + " Health | " + plr.additionalBulletCount.ToString() ;

                pnlGame.Invalidate();
            }

            checkSongEnded();
        }

        private void displayTextDuration(PowerUp p)
        {
            switch (p.type)
            {
                case 0:
                    lblDurDmg.Text = (p.maxDuration - p.currentDuration).ToString() + " Seconds";
                    break;
                case 1:
                    lblDurRate.Text = (p.maxDuration - p.currentDuration).ToString() + " Seconds";
                    break;
                case 2:
                    lblDurBullet.Text = (p.maxDuration - p.currentDuration).ToString() + " Seconds";
                    break;
            }

        }

        private void checkPlayerPowerUpCollision()
        {
            foreach (PowerUp power in powerUps)
            {
                if (power.collider.IntersectsWith(plr.colliderPlr))
                {
                    doPowerup(power);
                    power.collider = new Rectangle(99999, 99999, power.collider.Width, power.collider.Height);
                    displayDuration(power, true);
                    power.pickedUp = true;
                    mixer.AddMixerInput(new CachedSoundSampleProvider(cachedSounds[3]));
                }
            }
        }

        public void displayDuration(PowerUp p, bool alive)
        {
            switch(p.type)
            {
                case 0:
                    lblDurDmg.Visible = alive;
                    picDmgPower.Visible = alive;
                    break;
                case 1:
                    lblDurRate.Visible = alive;
                    picRatePower.Visible = alive;
                    break;
                case 2:
                    lblDurBullet.Visible = alive;
                    picBulletPower.Visible = alive;
                    break;
            }
        }

        public void doPowerup(PowerUp p)
        {
            switch (p.type)
            {
                case 0:
                    // Doubles damage
                    plr.additionalDamage = plr.damage;
                    break;
                case 1:
                    // Doubles fire rate
                    plr.additionalFireRate = (int)(plr.fireRate * 0.5);
                    break;
                case 2:
                    // Doubles bullet count
                    plr.additionalBulletCount = plr.bulletCount;
                    break;
                case 3:
                    // Heals 20%
                    plr.playerHealth += (plr.playerMaxHealth / 5);
                    if (plr.playerHealth > plr.playerMaxHealth)
                        plr.playerHealth = plr.playerMaxHealth;
                    lblHealth.Text = "Health: " + plr.playerHealth.ToString() + " / " + plr.playerMaxHealth.ToString();
                    break;
            }
        }

        private int calculateEnemyHealth()
        {
            return 20 + (int)(plr.level * 2.5);
        }

        private int calculateEnemyDamage()
        {
            return 10 + (int)(plr.level * 0.1);
        }

        private void UpdateScore(int score)
        {
            lblScore.Text = $"Score: {score}";

            int padding = 10;
            lblScore.Location = new Point(this.ClientSize.Width - lblScore.PreferredWidth - padding, 10);
        }

        private void checkEnemyCollision()
        {
            // Loops through every enemy, checks if they collide with eachother (and are alive), then pushes them apart
            for (int i = 0; i < enemies.Count; i++)
            {
                for (int j = i + 1; j < enemies.Count; j++)
                {
                    if (enemies[i].hitBox.IntersectsWith(enemies[j].hitBox) && !enemies[i].dead && !enemies[j].dead)
                    {
                        PushCollidingEnemies(enemies[i], enemies[j]);
                    }
                }
            }
            for(int i = 0; i < enemies.Count; i++)
            {
                for (int j = 0; j < obstacles.Count; j++)
                {
                    if (enemies[i].boundary.IntersectsWith(obstacles[j].hitBox) && !enemies[i].dead)
                    {
                        PushEnemyToObstacleCollision(enemies[i], obstacles[j]);
                    }
                }
            }
        }

        private void PushCollidingEnemies(Enemy eA, Enemy eB)
        {
            // Several different websites were used (Primarily StackOverflow)
            // Some things were originally used for circle collisions
            Rectangle object1 = eA.hitBox;
            Rectangle object2 = eB.hitBox;

            // Calculate the center of each enemy
            double center1X = eA.locationX + object1.Width / 2;
            double center1Y = eA.locationY + object1.Height / 2;
            double center2X = eB.locationX + object2.Width / 2;
            double center2Y = eB.locationY + object2.Height / 2;

            // Calculate the distance between the centers of both enemies
            double distanceX = center2X - center1X;
            double distanceY = center2Y - center1Y;
            // Use pythagorean theorem to find the distance between the two centers
            // This part took me a little to understand, but then if you just think of drawing a line straight down from one enemy, then drawing a line straight across from the second enemy, it forms a triangle. Then the distance would be the hypotenuse of the two legs.
            double distance = Math.Sqrt((distanceX * distanceX) + (distanceY * distanceY));

            // Finds the minimum distance right before they would overlap
            double minDist = (object1.Width + object2.Width) / 2;

            // Checks if the distance at which they are intersecting at is 
            if (distance < minDist)
            {
                // Find the exact amount they are overlapping by    
                double overlapAmount = (minDist - distance) / 2;

                // Finds the normalized direction to push them apart
                // (People who answer on stackoverflow are way too smart.)
                double normalDistanceX = distanceX / distance;
                double normalDistanceY = distanceY / distance;

                // Makes the push smaller and in turn smoother (Especially helps with some jittering)
                double pushStrength = 0.2;

                eA.locationX -= normalDistanceX * overlapAmount * pushStrength;
                eA.locationY -= normalDistanceY * overlapAmount * pushStrength;

                eB.locationX += normalDistanceX * overlapAmount * pushStrength;
                eB.locationY += normalDistanceY * overlapAmount * pushStrength;
            }
        }

        private void decreaseDeadTransparency()
        {
            List<Enemy> fullyDeadEnemies = new List<Enemy>();
            foreach (Enemy en in enemies)
            {
                if (en.dead)
                    en.transparency -= 0.1f;

                if (en.transparency <= 0f)
                    fullyDeadEnemies.Add(en);
            }

            foreach (Enemy deadEnemy in fullyDeadEnemies)
                enemies.Remove(deadEnemy);
        }

        private void frmGame_FormClosing(object sender, FormClosingEventArgs e)
        {
            Environment.Exit(0);
        }

        private void checkBulletCollision()
        {
            if (bullets.Count > 0)
            {
                List<Bullet> deadBullets = new List<Bullet>();
                List<Enemy> deadEnemies = new List<Enemy>();

                for (int i = bullets.Count - 1; i >= 0; i--)
                {
                    Bullet bullet = bullets[i];

                    for (int y = enemies.Count - 1; y >= 0; y--)
                    {
                        Enemy enemy = enemies[y];

                        if (bullet.collider.IntersectsWith(enemy.hitBox) && !enemy.dead && !bullet.enemiesHit.Contains(enemy))
                        {
                            enemy.health -= (plr.damage + plr.additionalDamage);
                            enemy.stunned = true;

                            bullet.piercing--;

                            bullet.enemiesHit.Add(enemy);

                            if (enemy.health <= 0)
                            {
                                enemy.dead = true;
                                killCount++;
                                updateExp(enemy.boss);
                            }

                            if (bullet.piercing <= 0)
                            {
                                deadBullets.Add(bullet);
                                break; // stop checking this bullet; it's spent
                            }
                        }
                    }

                    for (int j = 0; j < obstacles.Count; j++)
                    {
                        if (bullets[i].collider.IntersectsWith(obstacles[j].hitBox))
                            deadBullets.Add(bullets[i]);
                    }
                }

                foreach (Bullet z in deadBullets)
                    bullets.Remove(z);
                foreach (Enemy j in deadEnemies)
                    j.dead = true;
            }
        }

        public int calculateRequiredExp()
        {
            return plr.level == 1 ? 5 : (int)Math.Pow(plr.level - 1, 2) + 4;
        }

        private void updateExp(bool boss, int expAmount = -1)
        {
            expAmount = expAmount == -1 ? (int) (calculateEnemyHealth() * 0.1) : expAmount;
            plr.exp += expAmount;
            if (plr.exp >= plr.requiredExp)
            {
                int prevExp = plr.exp - plr.requiredExp;
                levelUp();
                if (plr.exp > plr.requiredExp)
                    plr.exp = prevExp;
            } else
            {
                int prevExp = plr.exp;
                if (boss)
                {
                    levelUp();
                    plr.exp = prevExp;
                }
            }
            updatePlayerInfoLabels();
        }

        private void levelUp()
        {
            plr.exp = 0;
            plr.level++;
            plr.requiredExp = calculateRequiredExp();
            plr.skillPoints++;
            bossSpawned = false;

            picNotification.Visible = true;

            mixer.AddMixerInput(new CachedSoundSampleProvider(cachedSounds[2]));
        }

        public void deleteIfBorder(Bullet b)
        {
            // Checks if the bullet is at the edge of the screen (or at it's final range)
            b.checkAtBorder();
            // Deletes it if it is
            if (b.outOfBounds)
                b.transparency = (int)(b.transparency * 0.5);
            if (b.transparency <= 5)
                bullets.Remove(b);
        }

        private void Form1_SizeChanged(object sender, EventArgs e)
        {
            setBounds();
            generateBorderObstacles();
            centerSkillPanel();
        }

        private void centerSkillPanel()
        {
            if (skillPanel == null)
                return;
            skillPanel.Left = (this.ClientSize.Width - skillPanel.Width) / 2;
            skillPanel.Top = (this.ClientSize.Height - skillPanel.Height) / 2;
        }

        private void centerDeathPanel()
        {
            if (deathPanel == null)
                return;
            deathPanel.Left = (this.ClientSize.Width - skillPanel.Width) / 2;
            deathPanel.Top = (this.ClientSize.Height - skillPanel.Height) / 2;
        }

        public void createBullet()
        {
            // Prevent any spam clicking that might bypass the fire rate
            if ((DateTime.Now - plr.lastShotTime).TotalMilliseconds < (plr.fireRate - plr.additionalFireRate))
                return;

            plr.lastShotTime = DateTime.Now;

            mixer.AddMixerInput(new CachedSoundSampleProvider(cachedSounds[0]));

            Point centerOfPlayer = new Point((int)(plr.colliderPlr.X + (plr.colliderPlr.Width / 2)), (int)(plr.colliderPlr.Y + (plr.colliderPlr.Height / 2)));
            if ((plr.bulletCount + plr.additionalBulletCount) > 1)
            {
                plr.spreadAngle = 2.5 * (plr.bulletCount + plr.additionalBulletCount);
                // How much to increase between each pellet inorder to reach the full 30 degrees
                double angleIncrease = plr.spreadAngle / ((plr.bulletCount + plr.additionalBulletCount) - 1);

                // Starting position of the bullet (The player)
                Point start = centerOfPlayer;
                // Target position of the bullet (Where you clicked)
                Point target = this.PointToClient(Cursor.Position);

                // Calculates the angle between the player and the cursor in DEGREES
                double baseAngle = Math.Atan2(target.Y - start.Y, target.X - start.X) * (180f / Math.PI);
                // Find the angle of the pellet on the far left
                double startingAngle = baseAngle - (plr.spreadAngle / 2);

                for (int i = 0; i < (plr.bulletCount + plr.additionalBulletCount); i++)
                {
                    // Find the angle of the next pellet (the first pellet is just startingAngle because i is 0)
                    double angle = startingAngle + (i * angleIncrease);
                    // Convert the found angle back into radians
                    double radAngle = angle * (Math.PI / 180);

                    // Calculate the final target based off of the calculated angle
                    // (this was not fun to find, circles and radians and degrees make my head hurt)
                    Point pelletTarget = new Point(Convert.ToInt32(start.X + Math.Cos(radAngle) * plr.bulletRange), Convert.ToInt32(start.Y + Math.Sin(radAngle) * plr.bulletRange));

                    // Add the new bullet to the list with 250 range and 2 pierce
                    bullets.Add(new Bullet(new Size(8, 8), start, pelletTarget, System.Drawing.Color.Black, plr.bulletRange, plr.pierce, plr.bulletSpeed));
                }
            } else
            {
                bullets.Add(new Bullet(new Size(8,8), centerOfPlayer, this.PointToClient(Cursor.Position), System.Drawing.Color.Black, plr.bulletRange, plr.pierce, plr.bulletSpeed));
            }
        }

        private void picPause_Click(object sender, EventArgs e)
        {
            paused = !paused;
            picNotification.Visible = false;
            showSkillMenu();
        }

        public void showSkillMenu()
        {
            skillPanel.SuspendLayout();
            skillPanel.Visible = paused;
            skillPanel.Enabled = paused;
            skillControls.Visible = paused;
            skillControls.Enabled = paused;
            skillPanel.ResumeLayout();
            skillPanel.Refresh();

            if (!paused)
            {
                pnlGame.Focus();
                pnlGame.Select();

                lblHealth.Text = "Health: " + plr.playerHealth.ToString() + " / " + plr.playerMaxHealth.ToString();
            }
            else
            {
                skillControls.showPanel();
            }
        }
    }
}

public class Obstacle
{
    public Rectangle hitBox = new Rectangle(0, 0, 0, 0);
    public Bitmap sprite;

    public Obstacle(Point loc, Size sz, Bitmap img)
    {
        hitBox = new Rectangle(loc, sz);
        sprite = img;
    }
}

public class Enemy
{
    // I know this is a little bit confusing but basically,
    // Boundary is for displaying, and Hitbox is for actually collisions etc    
    public Rectangle boundary = new Rectangle(0, 0, 0, 0);
    public Rectangle hitBox = new Rectangle(0, 0, 0, 0);

    // Stores the location as a double to make tracking the player more accurate and smoother (Tracking is jagged because of rounding errors if stored as an integer)
    public double locationX { get; set; } = 0;
    public double locationY { get; set; } = 0;

    // Stores how fast and in what direction the enemy moves
    public double velocityX { get; set; } = 0;
    public double velocityY { get; set; } = 0;

    // Stores the enemies health
    public int health { get; set; } = 10;

    // How much damage the enemy does per hit
    public int damage { get; set; } = 10;

    public Image sprite { get; set; }

    // The angle at which the enemy is facing
    public double angle { get; set; } = 0;

    public double speed { get; set; } = 0;

    public float transparency { get; set; } = 1.0f;
    public bool dead { get; set; } = false;
    public bool stunned { get; set; } = false;
    public int stunCount { get; set; } = 0;
    // Stunned for ((timer interval) * 5) milliseconds
    // 80-90ms
    public int maxStunLength { get; set; } = 5;
    public bool boss { get; set; } = false;

    public Enemy(Size sz, Point pt, bool bss = false, int hp = 10, int dmg = 10, double spd = 1, Image img = null)
    {
        // Doubles the size if it's a boss enemy
        sz = bss ? new Size(sz.Height * 2, sz.Width * 2) : sz;

        boundary = new Rectangle(pt, sz);
        // The hitbox is slightly smaller for 2 reasons. I wanted the enemies to collide with eachother slightly, that way
        //  it doesn't look like they have a forcefield

        int offsetX = (int)(sz.Width * 0.15);  // Half of the (1 - 0.7)
        int offsetY = (int)(sz.Height * 0.15);
        hitBox = new Rectangle(
            new Point(pt.X + offsetX, pt.Y + offsetY),
            new Size((int)(sz.Width * 0.7), (int)(sz.Height * 0.7))
        );

        locationX = pt.X;
        locationY = pt.Y;
        damage = bss ? dmg * 5 : dmg;
        speed = bss ? spd * 0.5 : spd;
        sprite = bss ? Resources.bossZombie : Resources.zombieNew;
        boss = bss;

        health = bss ? hp * 10 : hp;
    }

    public void calculateVelocity(Point plr)
    {
        if (!stunned)
        {
            // Calculate center of enemy
            double centerX = (locationX + hitBox.Width / 2.0);
            double centerY = (locationY + hitBox.Height / 2.0);

            // Calculate direction to the player
            Vector2 direction = new Vector2((float)(plr.X - centerX), (float)(plr.Y - centerY));
            direction = Vector2.Normalize(direction);

            // Adjust velocity and multiply by 2
            velocityX = direction.X * speed;
            velocityY = direction.Y * speed;
        } else
        {
            velocityX = 0;
            velocityY = 0;
        }
    }

    public void moveEnemy(List<Obstacle> obs)
    {
        // Math.Sign gives the literal sign of the integer, so a negative sign (minus) or a positive sign (plus) or zero
        // So Math.Sign gives -1, 0, or 1 whether the integer is negative, zero, or positive.
        // All this means is that Im moving the boundary one pixel at a time either negative or positive depending on the velocity
        int stepX = Math.Sign(velocityX);
        for (int i = 0; i < Math.Abs(velocityX); i++)
        {
            boundary.X += stepX;

            bool collided = false;
            foreach (Obstacle o in obs)
            {
                if (boundary.IntersectsWith(o.hitBox))
                {
                    boundary.X -= stepX; // Undo
                    velocityX = 0;
                    collided = true;
                    break;
                }
            }

            if (collided) break;
        }

        int stepY = Math.Sign(velocityY);
        for (int i = 0; i < Math.Abs(velocityY); i++)
        {
            boundary.Y += stepY;

            bool collided = false;
            foreach (Obstacle o in obs)
            {
                if (boundary.IntersectsWith(o.hitBox))
                {
                    boundary.Y -= stepY; // Undo
                    velocityY = 0;
                    collided = true;
                    break;
                }
            }

            if (collided) break;
        }

        locationX += velocityX;
        locationY += velocityY;

        try
        {
            hitBox.Location = new Point(Convert.ToInt32(locationX), Convert.ToInt32(locationY));
            boundary.Location = hitBox.Location;
        }
        catch (Exception ex) { }
    }

    public void CalculateRotation(Point screenPlayerPos, Point screenEnemyPos)
    {
        angle = stunned ? angle : Math.Atan2(screenPlayerPos.Y - screenEnemyPos.Y, screenPlayerPos.X - screenEnemyPos.X) * (180 / Math.PI);
    }
}

public class Bullet
{
    public Rectangle collider = new Rectangle(0, 0, 0, 0);
    public System.Drawing.Color color { get; set; }

    public int transparency { get; set; } = 255;

    // decrease by 1 after hitting an enemy
    public int piercing { get; set; } = 1;

    // How many pixels it can travel before dying
    public int range { get; set; } = 0;

    public Point startingLocation { get; set; }
    public Point targetLocation { get; set; }

    public double velocityX { get; set; } = 0;
    public double velocityY { get; set; } = 0;

    // Determines if the bullet either traveled it's max range, or is outside of the form
    public bool outOfBounds { get; set; } = false;

    // How fast the bullet travels
    public int bulletSpeed { get; set; } = 10;

    public List<Enemy> enemiesHit = new List<Enemy>();

    public Bullet(Size sz, Point loc, Point target, System.Drawing.Color clr, int rng = 500, int pierce = 0, int speed = 5)
    {
        collider = new Rectangle(loc, sz);
        color = clr;
        piercing = pierce;
        startingLocation = loc;
        targetLocation = target;
        range = rng;
        bulletSpeed = speed;

        calculateVelocity();
    }

    public void moveBullet()
    {
        // Moves bullet based on velocity
        if (!outOfBounds)
            collider.Location = new Point(Convert.ToInt32(collider.Location.X + velocityX), Convert.ToInt32(collider.Location.Y + velocityY));
    }

    public void calculateVelocity()
    {
        if (!outOfBounds)
        {
            // Calculates which direction to move the bullet in
            Vector2 direction = new Vector2(targetLocation.X - startingLocation.X, targetLocation.Y - startingLocation.Y);

            // Makes sure all directions & all clicking distances have the same constant speed (ex. going down & left isn't faster than top & right)
            // I was originally calculating the slope between the mouse and the player, but if you clicked further away, the slope would be higher, leading to a higher speed.
            direction = Vector2.Normalize(direction);

            velocityX = direction.X * bulletSpeed;
            velocityY = direction.Y * bulletSpeed;
        }
    }

    public void checkAtBorder()
    {
        if (!outOfBounds)
        {
            // Checks if the bullet is outside of the form
            if (collider.Location.X >= frmGame.boundX || collider.Location.Y >= frmGame.boundY || collider.Location.X < 0 || collider.Location.Y < 0)
            {
                outOfBounds = true;
                return;
            }

            // Euclidian Formula to calculate how far the bullet traveled
            // I think this is the best way, because it works for all directions, whereas if I had say, a negative x direction and a positive y direction, the distance traveled would be very small.
            double dx = collider.Location.X - startingLocation.X;
            double dy = collider.Location.Y - startingLocation.Y;
            double distanceTraveled = Math.Sqrt(dx * dx + dy * dy);

            if (distanceTraveled > range)
                outOfBounds = true;
        }
    }
}

public class Player
{
    public int playerHealth { get; set; } = 100;
    public int playerMaxHealth { get; set; } = 100;

    // Max Velocity
    public const double velocityCap = 5;

    // Amount to move location by (per tick, in pixels)
    public double velocityX { get; set; } = 0.00;
    public double velocityY { get; set; } = 0.00;

    // Amount to multiply velocity by when slowing down
    public double friction { get; set; } = 0.8;
    // 0 = Assault Rifle, 1 = Shotgun, 2 = Sniper.
    public int weaponType { get; set; }

    // Amount to increase velocity by when speeding up
    public double baseAcceleration { get; set; } = 1.0;
    public double acceleration { get; set; } = 1.0;

    // Delay between shots (in milliseconds)
    public double fireRate { get; set; }
    public double[] fireRates = { 100, 750, 1750 };
    public double baseFireRate { get; set; }
    // Distance each bullet travels (in pixels)
    public int bulletRange { get; set; }
    public int[] bulletRanges = { 500, 250, 2000 };

    public int pierce { get; set; } = 1;
    public int[] pierces = { 1, 1, 5 };

    public int damage { get; set; } = 5;
    public int[] damages = { 1, 3, 100 };

    public int bulletSpeed { get; set; } = 10;
    public int[] bulletSpeeds = { 10, 10, 20 };

    public int bulletCount { get; set; } = 1;
    public int[] bulletCounts { get; set; } = { 1, 7, 1 };
    public double spreadAngle { get; set; } = 0;
    public double[] spreadAngles { get; set; } = { 0, 30, 0 };

    // Stores the position and size of the player
    public Rectangle colliderPlr = new Rectangle();

    // Direction the player is facing
    public double playerAngle { get; set; } = 0f;

    // The last time a bullet was shot
    public DateTime lastShotTime { get; set; } = DateTime.MinValue;

    public const double frictionStopThreshold = 0.02;

    public Size plrSize = new Size(50, 50);

    public int exp { get; set; } = 0;
    public int requiredExp { get; set; } = 3;
    public int level { get; set; } = 0;

    public int skillPoints { get; set; } = 0;

    public int pointsInHealth { get; set; } = 0;
    public int pointsInDamage { get; set; } = 0;
    public int pointsInSpeed { get; set; } = 0;
    public int pointsInBulletCount { get; set; } = 0;
    public int pointsInBulletRange { get; set; } = 0;
    public int pointsInPierce { get; set; } = 0;
    public int pointsInFireRate { get; set; } = 0;

    public int additionalDamage { get; set; } = 0;
    public int additionalFireRate { get; set; } = 0;
    public int additionalBulletCount { get; set; } = 0;

    public int baseDamage { get; set; } = 0;

    public Bitmap plrSprite { get; set; }

    public Player(int health = 100, int type = 0, int fireRate = 75, int bulletRange = 500, int pierce = 0, int bulletSpeed = 10, int damage = 3, int bulletCount = 1, double spreadAngle = 0)
    {
        colliderPlr.Size = plrSize;
        moveToCenter();

        playerHealth = health;
        weaponType = type;

        this.fireRate = fireRates[type];
        this.bulletRange = bulletRanges[type];
        this.pierce = pierces[type];
        this.bulletSpeed = bulletSpeeds[type];
        this.damage = damages[type];
        this.bulletCount = bulletCounts[type];
        this.spreadAngle = spreadAngles[type];

        this.baseAcceleration = acceleration;
        this.baseFireRate = this.fireRate;
        this.baseDamage = this.damage;

        Bitmap[] sprites = {Resources.playerAR, Resources.playerShotgun, Resources.playerSniper };
        plrSprite = sprites[type];

        requiredExp = (int)Math.Pow(level - 1, 2);
    }

    public void moveToCenter()
    {
        colliderPlr.Location = new Point((frmGame.boundX / 2) - colliderPlr.Size.Width, (frmGame.boundY / 2) - colliderPlr.Size.Height);
    }

    public void updateRotation(Point screenPlayerPosition, Point mousePosition)
    {
        double angle = Math.Atan2(mousePosition.Y - screenPlayerPosition.Y, mousePosition.X - screenPlayerPosition.X) * (180 / Math.PI);
        if (Math.Abs(playerAngle - angle) > 1)
            playerAngle = angle;
    }

    public void updateVelocity(int direction)
    {
        switch (direction)
        {
            // W
            case 0:
                if (velocityY > -velocityCap)
                    velocityY -= acceleration;
                break;
            // S
            case 1:
                if (velocityY < velocityCap)
                    velocityY += acceleration;
                break;
            // A
            case 2:
                if (velocityX < velocityCap)
                    velocityX -= acceleration;
                break;
            // D
            case 3:
                if (velocityX > -velocityCap)
                    velocityX += acceleration;
                break;
        }
    }

    public void updatePosition()
    {
        colliderPlr.Location = new Point(Convert.ToInt32(colliderPlr.Location.X + velocityX), Convert.ToInt32(colliderPlr.Location.Y + velocityY));
    }

    public void updateHealth(int damage)
    {
        playerHealth -= damage;
    }

    public void applyFriction()
    {
        // Apply friction to the player
        velocityX *= friction;
        velocityY *= friction;

        // Completely stop the player instead of having the velocity slowly multiply until it becomes ~0.0000000000000000001
        // This piece of code might actually be entirely useless considering I'm casting it into an integer anyways, but yeah.
        if (velocityX < frictionStopThreshold && velocityX > -frictionStopThreshold)
            velocityX = 0;
        if (velocityY < frictionStopThreshold && velocityY > -frictionStopThreshold)
            velocityY = 0;
    }
}

public class PowerUp
{
    public Bitmap sprite { get; set; }
    public Rectangle collider { get; set; }
    public int currentDuration { get; set; } = 0;
    public int maxDuration { get; set; }

    // Double Damage = 0, Double Fire Rate = 1, Double Bullets = 2, Heal = 3
    public int type { get; set; }

    public bool pickedUp { get; set; } = false;

    public PowerUp(int type, Rectangle coll, Bitmap sprt, int maxDur)
    {
        this.type = type;
        this.collider = coll;
        this.sprite = sprt;
        this.maxDuration = maxDur;
    }

    public void undoPowerUp(Player player)
    {
        switch (type)
        {
            case 0:
                // Doubles damage
                player.additionalDamage = 0;
                break;
            case 1:
                // Doubles fire rate
                player.additionalFireRate = 0;
                break;
            case 2:
                player.additionalBulletCount = 0;
                break;
        }
    }
}

// Custom Panel instead of Designer panel
public class GamePanel : Panel
{
    // The player object!
    public Player plr;
    // Contains information about every enemy on the form
    public List<Enemy> enemies = new List<Enemy>();
    // Contains information about every bullet on the form
    public List<Bullet> bullets = new List<Bullet>();
    // Contains information about every obstacle on the form
    public List<Obstacle> obstacles = new List<Obstacle>();
    public List<PowerUp> powerUps = new List<PowerUp>();

    // W, S, A, D, Filler key for incorrect keys
    public bool[] heldKeys = { false, false, false, false, false };
    // Stores if the mouse is held down or not
    public bool mouseHeld = false;

    public int findKeyNumber(Keys e)
    {
        string[] stringDirection = { "W", "S", "A", "D" };

        for (int i = 0; i < stringDirection.Length; i++)
        {
            if (e.ToString() == stringDirection[i])
                // Immediately ends the function once the correct key is found
                return i;
        }
        // Returns 4 if no valid key is found (4 is just the index for invalid)
        return 4;
    }

    frmGame game;


    public GamePanel(frmGame gm)
    {
        this.DoubleBuffered = true;
        this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        this.UpdateStyles();
        
        this.TabStop = true;

        game = gm;
    }

    // I originally found painting from Landon, and Landon found it from stack overflow ( i think )
    // Although this is panel painting not form painting, but they are basically the same.
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        // Draws the player onto the screen
        drawPlayer(e.Graphics);

        for (int i = 0; i < bullets.Count; i++)
        {
            // Draws the bullet onto the screen
            drawBullet(e.Graphics, bullets[i]);
            // Checks if the bullet is out of bounds or reached it's max range, then deletes it if it is.
            game.deleteIfBorder(bullets[i]);
        }
        // Draw the enemy onto the screen
        foreach (Enemy en in enemies)
            drawEnemySprite(e.Graphics, en);

        foreach (Obstacle ob in obstacles)
            drawObstacles(e.Graphics, ob);

        foreach (PowerUp pwr in powerUps)
            drawPowerUps(e.Graphics, pwr);
    }

    public void drawPowerUps(Graphics g, PowerUp p)
    {
        g.ResetTransform();
        g.TranslateTransform(p.collider.Location.X, p.collider.Location.Y);
        g.DrawImage(p.sprite, new Rectangle(0, 0, p.collider.Width, p.collider.Height));
    }

    public void pnlGame_KeyDown(object sender, KeyEventArgs e)
    {
        heldKeys[findKeyNumber(e.KeyCode)] = true;

        if (e.KeyCode == Keys.Escape)
        {
            game.paused = !game.paused;
            game.picNotif.Visible = false;
            game.showSkillMenu();
        }
    }

    public void pnlGame_KeyUp(object sender, KeyEventArgs e)
    {
        heldKeys[findKeyNumber(e.KeyCode)] = false;
    }

    public void pnlGame_MouseDown(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            game.createBullet();
            mouseHeld = true;
        }
    }

    public void pnlGame_MouseUp(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
            mouseHeld = false;
    }

    public void drawPlayer(Graphics g)
    {
        // You actually dont need to reset the transform in my case because the player will always be drawn first, but it's there incase I ever draw anything before it on accident.
        g.ResetTransform();

        // Step 1: Move to the center of the player
        g.TranslateTransform(
            plr.colliderPlr.X + plr.colliderPlr.Width / 2,
            plr.colliderPlr.Y + plr.colliderPlr.Height / 2);

        // Step 2: Apply rotation
        g.RotateTransform((float)plr.playerAngle);

        // Step 3: Translate back by half-size to draw from top-left
        g.TranslateTransform(-plr.colliderPlr.Width / 2, -plr.colliderPlr.Height / 2);

        // Step 4: Draw the image
        g.DrawImage(plr.plrSprite, new Rectangle(0, 0, plr.colliderPlr.Width, plr.colliderPlr.Height));
    }

    public void drawObstacles(Graphics g, Obstacle o)
    {
        g.ResetTransform();
        g.TranslateTransform(o.hitBox.Location.X, o.hitBox.Location.Y);
        g.DrawImage(o.sprite, new Rectangle(0,0, o.hitBox.Width, o.hitBox.Height));
    }

    public void drawEnemySprite(Graphics g, Enemy e)
    {
        g.ResetTransform();

        Point center = new Point((int)(e.boundary.Location.X + e.boundary.Width / 2), (int)(e.boundary.Location.Y + e.boundary.Height / 2));

        g.TranslateTransform(center.X, center.Y);
        g.RotateTransform((float)e.angle);
        g.TranslateTransform(-e.boundary.Width / 2f, -e.boundary.Height / 2f);

        // Stack Overflow
        ColorMatrix matrix = new ColorMatrix
        {
            Matrix33 = e.transparency
        };
        ImageAttributes attributes = new ImageAttributes();
        attributes.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);

        g.DrawImage(e.sprite,new Rectangle(0, 0, e.boundary.Width, e.boundary.Height), 0, 0, e.sprite.Width, e.sprite.Height, GraphicsUnit.Pixel, attributes);

    }

    public void drawBullet(Graphics g, Bullet b)
    {
        // Moves the bullet based on it's velocity
        b.moveBullet();
        // Reset's the transform so we aren't drawing at the player's position still
        g.ResetTransform();

        System.Drawing.Brush br = new SolidBrush(System.Drawing.Color.FromArgb(b.transparency, b.color));
        // Draws a rectangle at the bullet's position and size
        g.FillEllipse(br, b.collider);
    }
}

public class DoubleBufferedPanel : Panel
{
    public DoubleBufferedPanel()
    {
        this.DoubleBuffered = true;
        this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        this.UpdateStyles();
    }
}

// This entire class is all from StackOverflow
public class CachedSound
{
    public float[] AudioData { get; private set; }
    public WaveFormat WaveFormat { get; private set; }

    public CachedSound(string audioFileName)
    {
        using (var audioFileReader = new AudioFileReader(audioFileName))
        {
            WaveFormat = audioFileReader.WaveFormat;
            var wholeFile = new List<float>((int)(audioFileReader.Length / 4));
            var readBuffer = new float[audioFileReader.WaveFormat.SampleRate * audioFileReader.WaveFormat.Channels];
            int samplesRead;
            while ((samplesRead = audioFileReader.Read(readBuffer, 0, readBuffer.Length)) > 0)
            {
                wholeFile.AddRange(readBuffer.Take(samplesRead));
            }
            AudioData = wholeFile.ToArray();
        }
    }
}

// This class is 100% Stack overflow, multiple sounds are hard
public class CachedSoundSampleProvider : ISampleProvider
{
    private readonly CachedSound cachedSound;
    private long position;

    public CachedSoundSampleProvider(CachedSound cachedSound)
    {
        this.cachedSound = cachedSound;
    }

    public WaveFormat WaveFormat => cachedSound.WaveFormat;

    public int Read(float[] buffer, int offset, int count)
    {
        var availableSamples = cachedSound.AudioData.Length - position;
        var samplesToCopy = Math.Min(availableSamples, count);
        Array.Copy(cachedSound.AudioData, position, buffer, offset, samplesToCopy);
        position += samplesToCopy;
        return (int)samplesToCopy;
    }
}