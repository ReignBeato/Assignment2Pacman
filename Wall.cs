/*
 * Wall Class - Assignment 2
 * ===========================
 * This class defines the Wall object used in the Pacman game.
 * Walls are immovable obstacles placed on the form that block Pacman and ghosts.
 * Each Wall is associated with a PictureBox control and can be used for collision detection.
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
    public class Wall
    {
        private PictureBox wallImage;

        // Added new parts for trying the key for Jira

        /// <summary>
        /// Initializes a new instance of the Wall class, setting the image position on the form.
        /// </summary>
        /// <param name="wallImage"></param>
        public Wall(PictureBox wallImage)
        {
            // Initialize the wall image and set its properties
            this.wallImage = wallImage;

            // Set the initial position of the wall image
            this.wallImage.Tag = "wall";  
        }

        /// <summary>
        /// Gets the bounds of the wall's image for collision detection.
        /// </summary>
        /// <returns></returns>
        public Rectangle GetBounds()
        {
            return wallImage.Bounds;
        }

        /// <summary>
        /// Hides the wall's image, making it invisible on the form.
        /// </summary>
        public void Hide()
        {
            wallImage.Visible = false;
        }

        /// <summary>
        /// Gets the PictureBox representing the wall's image.
        /// </summary>
        /// <returns></returns>
        public PictureBox GetPictureBox()
        {
            return wallImage;
        }
    }

}
