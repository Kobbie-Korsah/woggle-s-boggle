using System;
using System.Windows.Forms;

namespace Boggle_Project
{
    public partial class frmSettings : Form
    {
        // Hold reference to menu so we can navigate back.
        frmMenu menuForm;

        public frmSettings()
        {
            InitializeComponent();
            InitializeHandlers();
        }

        public frmSettings(frmMenu menuFormReference)
        {
            InitializeComponent();
            menuForm = menuFormReference;
            InitializeHandlers();
        }

        private void InitializeHandlers()
        {
            // Wire preset/custom duration buttons to their handlers.
            btn3MIN.Click += Btn3MIN_Click;
            btn6MIN.Click += Btn6MIN_Click;
            btn12MIN.Click += Btn12MIN_Click;
            btnCustom.Click += BtnCustom_Click;
        }

        private void Btn3MIN_Click(object sender, EventArgs e)
        {
            // Hard difficulty: 3-minute round.
            GameSettings.RoundDurationSeconds = 3 * 60;
            MessageBox.Show("Round length set to hard.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Btn6MIN_Click(object sender, EventArgs e)
        {
            // Medium difficulty: 6-minute round.
            GameSettings.RoundDurationSeconds = 6 * 60;
            MessageBox.Show("Round length set to medium.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Btn12MIN_Click(object sender, EventArgs e)
        {
            // Easy difficulty: 12-minute round.
            GameSettings.RoundDurationSeconds = 12 * 60;
            MessageBox.Show("Round length set to easy.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnCustom_Click(object sender, EventArgs e)
        {
            // Prompt for a custom round length (minutes) and apply it.
            int? minutes = PromptForMinutes("Custom Round Length", "Enter round length in minutes (whole number):", "5");
            if (!minutes.HasValue)
                return;

            GameSettings.RoundDurationSeconds = minutes.Value * 60;
            MessageBox.Show($"Round length set to {minutes.Value} minute(s).", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private int? PromptForMinutes(string title, string prompt, string defaultValue)
        {
            using (var dlg = new Form())
            {
                // Build a simple modal prompt for custom minutes.
                // Build the pop-up dialog shell (no designer here)
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog; 
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.Width = 420;
                dlg.Height = 170;
                dlg.Text = title;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.ShowInTaskbar = false;
                // ----------------------------------------------------

                var lbl = new Label() { Left = 12, Top = 12, AutoSize = true, Text = prompt };
                var txt = new TextBox() { Left = 12, Top = 40, Width = 380, Text = defaultValue };

                // Create OK/Cancel buttons manually
                var btnOk = new Button() { Text = "OK", Left = 220, Width = 80, Top = 75, DialogResult = DialogResult.OK };
                var btnCancel = new Button() { Text = "Cancel", Left = 310, Width = 80, Top = 75, DialogResult = DialogResult.Cancel };
                // ----------------------------------------------------

                // Add controls to the dialog and wire default buttons
                dlg.Controls.Add(lbl); // Add label to the form
                dlg.Controls.Add(txt); // Add textbox to the form
                dlg.Controls.Add(btnOk); // Add OK button to the form
                dlg.Controls.Add(btnCancel); // Add Cancel button to the form
                dlg.CancelButton = btnCancel; // Set Cancel button
                dlg.AcceptButton = btnOk; ; // Set OK button
                // ----------------------------------------------------

                
                var res = dlg.ShowDialog();

                // Process the result and parse minutes
                if (res == DialogResult.OK)
                {
                    if (int.TryParse(txt.Text.Trim(), out int minutes) && minutes > 0)
                        return minutes;

                    MessageBox.Show("Please enter a positive whole number for minutes.", "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                return null;
                // ----------------------------------------------------
            }
        }

        private void Form2_Load(object sender, EventArgs e) { }

        private void TextBox1_TextChanged(object sender, EventArgs e) { }

        private void Label1_Click(object sender, EventArgs e) { }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            // Go back to the main menu without applying additional changes.
            menuForm.Show();
            this.Hide();
        }
    }
}
