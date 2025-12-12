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
    public partial class frmMenu : Form
    {
        // Keep references to forms so we can reopen them without recreating.
        frmSettings settingsForm;
        SingleOrMulti Single_Multi;
        Game game;
        public frmMenu()
        {
            InitializeComponent();
            settingsForm = new frmSettings(this);
            Single_Multi = new SingleOrMulti(this);
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            // Start flow to choose single-player or multiplayer, hide menu.
            Single_Multi.Show();
            this.Hide();
        }

        private void Label2_Click(object sender, EventArgs e)
        {

        }

        private void Label3_Click(object sender, EventArgs e)
        {

        }

        private void FrmMenu_Load(object sender, EventArgs e)
        {

        }

        private void Button2_Click(object sender, EventArgs e)
        {
            // Open settings to adjust round length, hide menu.
            settingsForm.Show();
            this.Hide();
        }
    }
}
