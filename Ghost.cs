/*
 * Ghost Class - Assignment 2
 * ===========================
 * This class defines the behavior for the ghost characters in the Pacman game.
 * Ghosts move randomly around the form, avoiding walls, and optionally chasing Pacman
 * when ghost mode is enabled. It handles both random movement and simple AI chasing.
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
    internal class Ghost : Character
    {
        // Direction constants for ghost movement
        public const int MOVERIGHT = 0;
        public const int MOVELEFT = 1;
        public const int MOVEUP = 2;
        public const int MOVEDOWN = 3;

        // Random number generator for ghost movement
        private Random rand = new Random();

        /// <summary>
        /// Initializes a new instance of the Ghost class, setting the image position on the form.
        /// </summary>
        /// <param name="characterImage"></param>
        /// <param name="posnX"></param>
        /// <param name="posnY"></param>
        public Ghost(PictureBox characterImage, int posnX, int posnY) : base(characterImage, posnX, posnY)
        {
            characterImage.Top = posnY;
            characterImage.Left = posnX;
        }

        /// <summary>
        /// Sets the position of the ghost on the form.
        /// </summary>
        /// <returns></returns>
        public int GetPosnX() => PosnX;

        /// <summary>
        /// Gets the Y position of the ghost on the form.
        /// </summary>
        /// <returns></returns>
        public int GetPosnY() => PosnY;

        /// <summary>
        /// Moves the ghost randomly around the form, avoiding walls.
        /// </summary>
        /// <param name="formWidth"></param>
        /// <param name="formHeight"></param>
        /// <param name="walls"></param>
        public void moveGhost(int formWidth, int formHeight, List<Wall> walls)
        {
            int direction = rand.Next(0, 4);
            int newX = PosnX;
            int newY = PosnY;

            switch (direction)
            {
                case MOVERIGHT: newX += 20; break;
                case MOVELEFT: newX -= 20; break;
                case MOVEUP: newY -= 20; break;
                case MOVEDOWN: newY += 20; break;
            }

            Rectangle newBounds = new Rectangle(newX, newY, characterImage.Width, characterImage.Height);

            // Check wall collisions using List<Wall>
            foreach (var wall in walls)
            {
                if (newBounds.IntersectsWith(wall.GetBounds()))
                {
                    // Stop if hitting wall
                    return;
                }
            }

            // Move if no collision
            SetPosition(newX, newY);
        }

        /// <summary>
        /// Moves the ghost towards Pacman with a probability of chasing.
        /// </summary>
        /// <param name="pacman"></param>
        /// <param name="formWidth"></param>
        /// <param name="formHeight"></param>
        /// <param name="walls"></param>
        /// <param name="rand"></param>
        /// <param name="chaseProbability"></param>
        public void moveGhostChase(Pacman pacman, int formWidth, int formHeight, List<Wall> walls, Random rand, double chaseProbability = 0.5)
        {
            if (rand.NextDouble() > chaseProbability)
            {
                moveGhost(formWidth, formHeight, walls);
                return;
            }

            // 0 = horizontal, 1 = vertical
            int axis = rand.Next(0, 2); 
            int newX = PosnX;
            int newY = PosnY;

            // vertical chase
            if (axis == 1) 
            {
                if (pacman.GetPosnY() < PosnY)
                    newY -= 20;
                else if (pacman.GetPosnY() > PosnY)
                    newY += 20;
            }
            
            // horizontal chase
            else 
            {
                if (pacman.GetPosnX() < PosnX)
                    newX -= 20;
                else if (pacman.GetPosnX() > PosnX)
                    newX += 20;
            }

            Rectangle newBounds = new Rectangle(newX, newY, characterImage.Width, characterImage.Height);

            // Check collision with walls using List<Wall>
            foreach (var wall in walls)
            {
                if (newBounds.IntersectsWith(wall.GetBounds()))
                {   
                    // Stop if hitting wall
                    return;
                }
            }

            // Move if no collision
            SetPosition(newX, newY);
        }
    }
}
