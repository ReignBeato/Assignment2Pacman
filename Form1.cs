/* 
 * Assignment 2 - Pacman Game
 * Author: Reign Beato
 * ===========================
 * This code implements a simple Pacman game with walls, ghosts, and a timer.
 * It is a simulation of the Pacman game where the player controls Pacman
 * and tries to avoid ghosts while collecting kibbles. It is a timered game
 * where the player must collect all kibbles before time runs out.
 */

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace Assignment2Pacman
{
    /// <summary>
    /// Main game form for the Pacman game.
    /// </summary>
    public partial class Game : Form
    {
        // Declare game characters and elements
        private Pacman pacman;
        private List<Wall> walls = new List<Wall>();
        private List<Ghost> ghosts = new List<Ghost>();

        // Initial positions for Pacman and Ghosts
        private int InitialPacmanPosnX = 265;
        private int InitialPacmanPosnY = 219;
        private int[] ghostInitialXs = { 483, 483, 83, 58 };
        private int[] ghostInitialYs = { 51, 448, 51, 354 };

        // Timer settings (2 minutes in seconds)
        private int totalSeconds = 2 * 60;

        // Random number generator for ghost movements
        private Random rand = new Random();

        /// <summary>
        /// Initializes the form, sets up game objects and their initial positions, and detects walls and ghosts.
        /// </summary>
        public Game()
        {
            InitializeComponent();

            // Allows form to capture keypresses
            this.KeyPreview = true;

            // Initialize Pacman at starting position
            pacman = new Pacman(pacmanPictureBox, InitialPacmanPosnX, InitialPacmanPosnY);

            // Easier way to find and process specific controls on the form by their Tag value at runtime
            // Source: ChatGPT
            // Add all PictureBoxes with tag "wall" into the walls list
            foreach (Control c in this.Controls)
            {
                if (c is PictureBox && c.Tag != null && c.Tag.ToString() == "wall")
                { 
                walls.Add(new Wall((PictureBox)c));
                }
            }

            // Add all PictureBoxes with tag "ghost" into the ghosts list and set their initial positions
            int index = 0;
            foreach (Control c in this.Controls)
            {
                if (c is PictureBox pb && pb.Tag?.ToString() == "ghost")
                {
                    ghosts.Add(new Ghost(pb, ghostInitialXs[index], ghostInitialYs[index]));
                    ghosts[index].SetPosition(ghostInitialXs[index], ghostInitialYs[index]);
                    index++;
                    if (index >= ghostInitialXs.Length) break;
                }
            }
        }

        /// <summary>
        /// Handles the form load event, initializes the timer, and sets the initial timer label.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Game_Load(object sender, EventArgs e)
        {
            timer1 = new Timer();
            timer1.Interval = 500; 
            timer1.Tick += timer1_Tick;
            UpdateTimerLabel();
        }

        /// <summary>
        /// Handles the timer tick event, updates the timer label, moves ghosts, checks for collisions.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (totalSeconds > 0)
            {
                // Decrease remaining time
                totalSeconds--;
                UpdateTimerLabel();

                foreach (var g in ghosts)
                {
                    if (ghostmodeCheckBox.Checked)
                    {
                        // 50% chance to chase
                        g.moveGhostChase(pacman, this.ClientSize.Width, this.ClientSize.Height, walls, rand, 0.5);
                    }
                    else
                    {
                        g.moveGhost(this.ClientSize.Width, this.ClientSize.Height, walls);
                    }

                    // Collision check between Pacman and ghosts
                    if (pacman.GetBounds().IntersectsWith(g.GetBounds()))
                    {
                        timer1.Stop();
                        AskRestart("Caught by a ghost! Play again?");
                        return;
                    }
                }
            }
            else
            {
                timer1.Stop();

                // Checks if any kibbles remain
                bool kibblesLeft = this.Controls.OfType<PictureBox>().Any(pb => pb.Tag?.ToString() == "kibble" && pb.Visible);
                if (kibblesLeft)
                {
                    AskRestart("Time's up! You lost! Play again?");
                }
                else
                {
                    AskRestart("Congratulations! You won! Play again?");
                }
            }
        }

        /// <summary>
        /// Prompts the user to restart the game or exit after a game over condition.
        /// </summary>
        /// <param name="message"></param>
        private void AskRestart(string message)
        {
            var result = MessageBox.Show(message, "Game Over", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                ResetGame();
            }
            else
            {
                MessageBox.Show("Thanks for playing!", "Goodbye", MessageBoxButtons.OK);
                this.Close(); 
            }
        }

        /// <summary>
        /// Updates the timer label to display the remaining time in MM : SS format.
        /// </summary>
        private void UpdateTimerLabel()
        {
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;
            timerLabel.Text = $"{minutes:D2} : {seconds:D2}";
        }

        /// <summary>
        /// Handles key down events for Pacman movement, updates score, and checks for collisions with ghosts.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Game_KeyDown(object sender, KeyEventArgs e)
        {
            // Start the timer on first key press
            if (timer1.Enabled == false)
            {
                timer1.Start();
            }

            bool moved = false;

            // Move Pacman based on key pressed
            switch (e.KeyCode)
            {
                case Keys.Right:
                    pacman.movePacman(Pacman.MOVERIGHT, this.ClientSize.Width, this.ClientSize.Height, walls);
                    pacman.UpdateImageDirection(Pacman.MOVERIGHT);
                    moved = true;
                    break;

                case Keys.Left:
                    pacman.movePacman(Pacman.MOVELEFT, this.ClientSize.Width, this.ClientSize.Height, walls);
                    pacman.UpdateImageDirection(Pacman.MOVELEFT);
                    moved = true;
                    break;

                case Keys.Up:
                    pacman.movePacman(Pacman.MOVEUP, this.ClientSize.Width, this.ClientSize.Height, walls);
                    pacman.UpdateImageDirection(Pacman.MOVEUP);
                    moved = true;
                    break;

                case Keys.Down:
                    pacman.movePacman(Pacman.MOVEDOWN, this.ClientSize.Width, this.ClientSize.Height, walls);
                    pacman.UpdateImageDirection(Pacman.MOVEDOWN);
                    moved = true;
                    break;
            }

            if (moved)
            {
                // Update score display
                scoreLabel.Text = "Score: " + pacman.GetScore();

                // Check collision after move
                foreach (var g in ghosts)
                {
                    if (pacman.GetBounds().IntersectsWith(g.GetBounds()))
                    {
                        timer1.Stop();
                        AskRestart("Caught by a ghost! Play again?");
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// Resets the game to its initial state, including Pacman's position, ghost positions, and kibble visibility.
        /// </summary>
        private void ResetGame()
        {
            // Reset Pacman position
            pacman.SetPosition(InitialPacmanPosnX, InitialPacmanPosnY);

            for (int i = 0; i < ghosts.Count; i++)
            {
                ghosts[i].SetPosition(ghostInitialXs[i], ghostInitialYs[i]);
            }

            // // Show all kibbles again
            foreach (Control c in this.Controls)
            {
                if (c is PictureBox pb && pb.Tag?.ToString() == "kibble")
                    pb.Visible = true;
            }

            // Reset timer and score
            pacman.score = 0;
            scoreLabel.Text = "Score: 0";
            totalSeconds = 2 * 60;
            UpdateTimerLabel();
        }

        /// <summary>
        /// Processes command keys for arrow keys to control Pacman movement.
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="keyData"></param>
        /// <returns></returns>
        /// Source: ChatGPT
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                // If the pressed key is one of the arrow keys
                case Keys.Right:
                case Keys.Left:
                case Keys.Up:
                case Keys.Down:

                    // Manually call the Game_KeyDown method to handle movement
                    Game_KeyDown(this, new KeyEventArgs(keyData));

                    // Return true to tell Windows Forms: 
                    // “I handled this key — don’t pass it to any other control.”
                    return true; 

                default:

                    // For any other key, let the base Form class handle it normally
                    return base.ProcessCmdKey(ref msg, keyData);
            }
        }
    }
}
