/*
 * Pacman Class - Assignment 2
 * ===========================
 * Inherits from the Character class. 
 * This class manages the Pacman character's movement, 
 * image direction updates, score tracking, 
 * and collision detection with walls and kibbles.
 */

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment2Pacman
{
    internal class Pacman : Character
    {
        // Direction constants
        public const int MOVERIGHT = 0;
        public const int MOVELEFT = 1;
        public const int MOVEUP = 2;
        public const int MOVEDOWN = 3;

        // Current movement direction and score
        public int go_Direction = MOVERIGHT;
        public int score = 0;

        /// <summary>
        /// Initializes a new instance of the Pacman class, setting the image position on the form.
        /// </summary>
        /// <param name="characterImage"></param>
        /// <param name="posnX"></param>
        /// <param name="posnY"></param>
        public Pacman(PictureBox characterImage, int posnX, int posnY) : base(characterImage, posnX, posnY)
        {
            characterImage.Top = posnY;
            characterImage.Left = posnX;
        }

        /// <summary>
        /// Moves Pacman in the specified direction if there’s no wall collision,
        /// updates Pacman's position, and checks for kibble collection.
        /// </summary>
        /// <param name="go_Direction"></param>
        /// <param name="formWidth"></param>
        /// <param name="formHeight"></param>
        /// <param name="walls"></param>
        public void movePacman(int go_Direction, int formWidth, int formHeight, List<Wall> walls)
        {
            // Store current position
            int newX = PosnX;
            int newY = PosnY;

            // Update position based on direction
            switch (go_Direction)
            {
                case MOVERIGHT: newX += 10; break;
                case MOVELEFT: newX -= 10; break;
                case MOVEUP: newY -= 10; break;
                case MOVEDOWN: newY += 10; break;
            }

            Rectangle newBounds = new Rectangle(newX, newY, characterImage.Width, characterImage.Height);

            // Use Bounds.IntersectsWith for wall collision
            foreach (var wall in walls)
            {
                if (newBounds.IntersectsWith(wall.GetBounds()))
                {
                    // Stop movement if hitting wall
                    return;
                }
            }

            SetPosition(newX, newY);

            // Kibble collision (still use Control collection here or cache kibbles if you want)
            foreach (Control c in characterImage.Parent.Controls)
            {
                if (c is PictureBox pb && pb.Tag?.ToString() == "kibble" && pb.Visible)
                {
                    if (characterImage.Bounds.IntersectsWith(pb.Bounds))
                    {
                        pb.Visible = false;
                        score++;
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="direction"></param>
        public void UpdateImageDirection(int direction)
        {
            // Update the character image based on the current direction
            switch (direction)
            {
                case MOVERIGHT:
                    characterImage.Image = Properties.Resources.pacman; 
                    break;
                case MOVELEFT:
                    characterImage.Image = Properties.Resources.pacmanLeft;
                    break;
                case MOVEUP:
                    characterImage.Image = Properties.Resources.pacmanUp;
                    break;
                case MOVEDOWN:
                    characterImage.Image = Properties.Resources.pacmanDown;
                    break;
            }
        }

        /// <summary>
        /// Returns the current score of Pacman.
        /// </summary>
        /// <returns></returns>
        public int GetScore()
        {
            return score;
        }

        /// <summary>
        /// Returns the current position of Pacman in X and Y coordinates.
        /// </summary>
        /// <returns></returns>
        public int GetPosnX()
        {
            return PosnX; 
        }

        /// <summary>
        /// Returns the current position of Pacman in Y coordinate.
        /// </summary>
        /// <returns></returns>
        public int GetPosnY()
        {
            return PosnY;
        }

    }

}
