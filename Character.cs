/*
 * Character Class - Assignment 2
 * ===========================
 * This abstract class defines a generic Character for the Pacman game.
 * Both Pacman and Ghost classes inherit from this class since they share common features:
 * like having an image, a position, and the ability to get/set positions.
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
    public abstract class Character
    {
        // Position of the character on the form
        private int posnX;
        private int posnY;

        // PictureBox representing the character's image
        protected PictureBox characterImage;

        /// <summary>
        /// Initializes a new instance of the Character class, setting the image position on the form.
        /// </summary>
        /// <param name="characterImage"></param>
        /// <param name="posnX"></param>
        /// <param name="posnY"></param>
        public Character(PictureBox characterImage, int posnX, int posnY)
        {
            this.characterImage = characterImage;
            this.posnX = posnX;
            this.posnY = posnY;
        }

        /// <summary>
        /// Gets the bounds of the character's image for collision detection.
        /// </summary>
        /// <returns></returns>
        public Rectangle GetBounds()
        {
            return characterImage.Bounds;
        }

        /// <summary>
        /// Hides the character's image.
        /// </summary>
        protected int PosnX
        {
            get { return posnX; }
            set { posnX = value; }
        }

        /// <summary>
        /// Gets or sets the Y position of the character on the form.
        /// </summary>
        protected int PosnY
        {
            get { return posnY; }
            set { posnY = value; }
        }

        /// <summary>
        /// Gets the X position of the character on the form.
        /// </summary>
        public int PositionX
        {
            get { return posnX; }
        }

        /// <summary>
        /// Gets the Y position of the character on the form.
        /// </summary>
        public int PositionY
        {
            get { return posnY; }
        }

        /// <summary>
        /// Sets the position of the character on the form.
        /// </summary>
        /// <param name="newX"></param>
        /// <param name="newY"></param>
        public void SetPosition(int newX, int newY)
        {
            posnX = newX;
            posnY = newY;

            // Update the character's PictureBox position visually on the form
            characterImage.Left = posnX;
            characterImage.Top = posnY;
        }
    }

}
