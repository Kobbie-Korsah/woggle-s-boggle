using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Boggle_Project
{
    public partial class SingleOrMulti : Form
    {
        // References to navigate between menu, single-player, and multiplayer forms.
        frmMenu menuForm;
        Game gameForm;
        MultiplayerGame multiGameForm;

        public SingleOrMulti(frmMenu menuFormReference)
        {
            InitializeComponent();
            menuForm = menuFormReference;
        }

        // Single Player button/picture click
        private void SinglePlayer_Click(object sender, EventArgs e)
        {
            // Create or reuse the single-player form, then start a fresh round.
            // Create new Game form if it doesn't exist or was closed
            if (gameForm == null || gameForm.IsDisposed)
            {
                gameForm = new Game(this, menuForm);
            }

            // Start a fresh round each time
            gameForm.StartRound();
            gameForm.Show();
            this.Hide();
        }

        // Multiplayer button/picture click
        private void MultiPlayer_Click(object sender, EventArgs e)
        {
            // Create or reuse the multiplayer form and show it.
            // Create new MultiplayerGame form if it doesn't exist or was closed
            if (multiGameForm == null || multiGameForm.IsDisposed)
            {
                multiGameForm = new MultiplayerGame(this, menuForm);
            }

            multiGameForm.Show();
            this.Hide();
        }

        // PictureBox1 click (map to Single Player)
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            SinglePlayer_Click(sender, e);
        }

        // PictureBox2 click (map to Multiplayer) 
        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            MultiPlayer_Click(sender, e);
        }

        // Optional: Add a back button handler if you have one
        private void BackButton_Click(object sender, EventArgs e)
        {
            // Return to the main menu.
            menuForm.Show();
            this.Hide();
        }
    }
}
