using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Boggle_Project
{
    public partial class Game : Form
    {
        // Form references and core round state.
        frmMenu menuForm;
        SingleOrMulti singleOrMultiForm;
        private int remainingSeconds;

        // Single shared Random so dice rerolls stay unpredictable without reseeding every click
        private readonly Random rng = new Random();

        // Cached references to all 16 dice buttons for fast iteration
        private Button[] diceButtons;
        private Dictionary<Button, Point> buttonCoords;

        // Track which dice the player has selected while spelling the current word
        private List<Button> selectedDice = new List<Button>();

        // Word dictionary loaded once for the whole app (shared between forms)
        private readonly HashSet<string> validWords = DictionaryProvider.ValidWords;

        // Words already submitted this round to prevent duplicates
        private HashSet<string> usedWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // Running score for the current round
        private int score = 0;

        // Minimum word length (standard Boggle rule)
        private const int MIN_WORD_LENGTH = 3;

        public Game()
        {
            InitializeComponent();
            InitializeDiceHelpers();
        }

        public Game(SingleOrMulti singleOrMultiForm, frmMenu menuFormReference)
        {
            InitializeComponent();
            menuForm = menuFormReference;
            InitializeDiceHelpers();
            this.singleOrMultiForm = singleOrMultiForm;
        }

        // Set up dice button references and wire up click handlers
        private void InitializeDiceHelpers()
        {
            // Collect all dice buttons and build adjacency map.
            diceButtons = new[]
            {
                die1, die2, die3, die4,
                die5, die6, die7, die8,
                die9, die10, die11, die12,
                die13, die14, die15, die16
            };
            BuildDiceCoordinateMap();

            // Wire up events (remove first to avoid duplicates if designer rehooks)
            foreach (var btn in diceButtons)
            {
                btn.Click -= Die_Click; // Remove first to avoid duplicates
                btn.Click += Die_Click;
            }

            // Wire Refresh button
            Refreshbtn.Click -= Refreshbtn_Click;
            Refreshbtn.Click += Refreshbtn_Click;

            // Wire Enter button
            Enterbtn.Click -= Enterbtn_Click;
            Enterbtn.Click += Enterbtn_Click;
        }

        private void BuildDiceCoordinateMap()
        {
            buttonCoords = new Dictionary<Button, Point>(diceButtons.Length);
            for (int i = 0; i < diceButtons.Length; i++)
            {
                int row = i / gridSize;
                int col = i % gridSize;
                buttonCoords[diceButtons[i]] = new Point(row, col);
            }
        }

        private void GroupBox1_Enter(object sender, EventArgs e)
        {
        }

        // Designer timer tick: counts down once per second and ends the round at zero
        private void Timer1_Tick(object sender, EventArgs e)
        {
            // Count down once per second; stop and finish when it hits zero.
            if (remainingSeconds > 0)
            {
                remainingSeconds--;
                timer_show.Text = FormatTime(remainingSeconds);

                if (remainingSeconds == 0)
                {
                    timer1.Stop();
                    EndGame();
                }
            }
        }

        // End-of-round helper: disable input and show final stats
        private void EndGame()
        {
            // Disable input and show end-of-round summary.
            Enterbtn.Enabled = false;

            // Disable all dice buttons
            foreach (var btn in diceButtons)
            {
                btn.Enabled = false;
            }

            DialogResult result = MessageBox.Show(
                $"Time's up!\n\nYour Final Score: {score}\nWords Found: {usedWords.Count}",
                "Round Finished",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void Label1_Click(object sender, EventArgs e)
        {
        }

        private void Game_Load(object sender, EventArgs e)
        {
            if (!timer1.Enabled)
            {
                StartRound();
            }
        }

        // Public: start a new round (full reset of timer/score/board)
        public void StartRound()
        {
            // Reset timer, score, used words, dice letters, and UI state.
            timer1.Stop();
            remainingSeconds = GameSettings.RoundDurationSeconds > 0 ? GameSettings.RoundDurationSeconds : 3 * 60;
            timer_show.Text = FormatTime(remainingSeconds);

            score = 0;
            usedWords.Clear();
            ResetSelectionAndColors();
            AssignRandomLetters();

            Enterbtn.Enabled = true;
            foreach (var btn in diceButtons)
            {
                btn.Enabled = true;
            }

            UpdateScoreDisplay();

            timer1.Interval = 1000;
            timer1.Start();
        }

        // Public: stop the current round timer
        public void StopRound()
        {
            if (timer1.Enabled)
                timer1.Stop();
        }

        private string FormatTime(int seconds)
        {
            int m = seconds / 60;
            int s = seconds % 60;
            return $"{m:00}:{s:00}";
        }

        private void Label2_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void button13_Click(object sender, EventArgs e)
        {
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        private void button13_Click_1(object sender, EventArgs e)
        {
            StopRound();
            menuForm.Show();
            this.Hide();
        }

        private void die4_Click(object sender, EventArgs e)
        {
        }

        // Refresh button click handler
        private void Refreshbtn_Click(object sender, EventArgs e)
        {
            RefreshDice();
        }

        // Refresh the dice with new random letters (keep score/timer as-is)
        private void RefreshDice()
        {
            ResetSelectionAndColors();
            AssignRandomLetters();
        }

        private void die14_Click(object sender, EventArgs e)
        {
        }

        private void die15_Click(object sender, EventArgs e)
        {
        }

        private void die16_Click(object sender, EventArgs e)
        {
        }

        private void die13_Click(object sender, EventArgs e)
        {
        }

        private Button lastClicked = null;
        private readonly int gridSize = 4; // 4x4 board (row/col math for adjacency)

        private bool AreAdjacent(Button a, Button b)
        {
            // Ensure new click is next to the last clicked die (including diagonals).
            if (a == null || b == null) return true; // first click allowed

            if (!buttonCoords.TryGetValue(a, out Point coordA) ||
                !buttonCoords.TryGetValue(b, out Point coordB))
            {
                return false;
            }

            return Math.Abs(coordA.X - coordB.X) <= 1 && Math.Abs(coordA.Y - coordB.Y) <= 1;
        }

        private void FlashRed(Button btn)
        {
            btn.BackColor = Color.Red;

            Timer t = new Timer();
            t.Interval = 300;
            t.Tick += (s, e) =>
            {
                btn.BackColor = SystemColors.Control;
                t.Stop();
                t.Dispose();
            };
            t.Start();
        }

        // Flash all selected dice green (valid word)
        private void FlashGreen(List<Button> buttons)
        {
            // Set all to green first
            foreach (var btn in buttons)
            {
                btn.BackColor = Color.LightGreen;
            }

            Timer t = new Timer();
            t.Interval = 500;
            t.Tick += (s, e) =>
            {
                foreach (var btn in buttons)
                {
                    btn.BackColor = SystemColors.Control;
                }
                t.Stop();
                t.Dispose();
            };
            t.Start();
        }

        // Flash all selected dice red (invalid word)
        private void FlashRedAll(List<Button> buttons)
        {
            // Set all to red first
            foreach (var btn in buttons)
            {
                btn.BackColor = Color.Red;
            }

            Timer t = new Timer();
            t.Interval = 500;
            t.Tick += (s, e) =>
            {
                foreach (var btn in buttons)
                {
                    btn.BackColor = SystemColors.Control;
                }
                t.Stop();
                t.Dispose();
            };
            t.Start();
        }

        private void Die_Click(object sender, EventArgs e)
        {
            Button clicked = sender as Button;

            // If this die is already selected, remove it (toggle off)
            if (selectedDice.Contains(clicked))
            {
                // Remove this die and all dice selected after it
                int index = selectedDice.IndexOf(clicked);

                // Reset colors for removed dice
                for (int i = index; i < selectedDice.Count; i++)
                {
                    selectedDice[i].BackColor = SystemColors.Control;
                }

                // Remove from list
                selectedDice.RemoveRange(index, selectedDice.Count - index);

                // Update last clicked
                if (selectedDice.Count > 0)
                {
                    lastClicked = selectedDice[selectedDice.Count - 1];
                }
                else
                {
                    lastClicked = null;
                }

                UpdateWordDisplay();
                return;
            }

            // Check adjacency for new selections
            if (!AreAdjacent(lastClicked, clicked))
            {
                // Reject non-adjacent selections with a quick flash.
                FlashRed(clicked);
                return;
            }

            // Valid adjacent move: turn it green and add to selection
            clicked.BackColor = Color.LightGreen;
            selectedDice.Add(clicked);
            lastClicked = clicked;

            // Update the word display
            UpdateWordDisplay();
        }

        // Update label to show current word being formed
        private void UpdateWordDisplay()
        {
            StringBuilder word = new StringBuilder();
            foreach (var btn in selectedDice)
            {
                word.Append(btn.Text);
            }

            Entered_Text.Text = word.ToString();
        }

        // Update score display 
        private void UpdateScoreDisplay()
        {
            
            lblScore.Text = $"Score: {score}";
            
        }

        private void ResetSelectionAndColors()
        {
            foreach (var btn in diceButtons)
            {
                btn.BackColor = SystemColors.Control;
            }

            selectedDice.Clear();
            lastClicked = null;
            UpdateWordDisplay();
        }

        private void AssignRandomLetters()
        {
            for (int i = 0; i < diceButtons.Length; i++)
            {
                char c = (char)('A' + rng.Next(26));
                string letter = (c == 'Q') ? "Qu" : c.ToString();
                diceButtons[i].Text = letter;
            }
        }

        // Calculate points based on word length 
        private int CalculatePoints(string word)
        {
            // Screenshot 14 (lines 415-508): Scoring table and Enter click validation.
            // Standard Boggle scoring table by word length.
            int length = word.Length;
            if (length < 3) return 0;
            if (length == 3 || length == 4) return 1;
            if (length == 5) return 2;
            if (length == 6) return 3;
            if (length == 7) return 5;
            return 11; // 8+
        }

        // Enter button click handler - submits the current word
        private void Enterbtn_Click(object sender, EventArgs e)
        {
            // Validate selection (length, duplicate, dictionary) and score it.
            if (selectedDice.Count == 0)
            {
                MessageBox.Show("Please select some letters first!", "No Word", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Build the word
            StringBuilder word = new StringBuilder();
            foreach (var btn in selectedDice)
            {
                word.Append(btn.Text);
            }

            string submittedWord = word.ToString().ToUpper();

            // Check minimum length
            if (submittedWord.Length < MIN_WORD_LENGTH)
            {
                List<Button> diceToFlash = new List<Button>(selectedDice);
                selectedDice.Clear();
                lastClicked = null;
                UpdateWordDisplay();
                FlashRedAll(diceToFlash);
                MessageBox.Show($"Word must be at least {MIN_WORD_LENGTH} letters long!", "Too Short", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if word was already used
            if (usedWords.Contains(submittedWord))
            {
                List<Button> diceToFlash = new List<Button>(selectedDice);
                selectedDice.Clear();
                lastClicked = null;
                UpdateWordDisplay();
                FlashRedAll(diceToFlash);
                MessageBox.Show("You've already used that word!", "Already Used", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if word is valid in dictionary
            if (validWords.Contains(submittedWord))
            {
                // Valid word - flash green
                int points = CalculatePoints(submittedWord);
                score += points;
                usedWords.Add(submittedWord);
                UpdateScoreDisplay();

                // Make a copy of selected dice for the flash animation
                List<Button> diceToFlash = new List<Button>(selectedDice);

                // Clear selection immediately
                selectedDice.Clear();
                lastClicked = null;
                UpdateWordDisplay();

                // Flash green
                FlashGreen(diceToFlash);


            }
            else
            {
                // Invalid word - flash red
                List<Button> diceToFlash = new List<Button>(selectedDice);

                // Clear selection immediately
                selectedDice.Clear();
                lastClicked = null;
                UpdateWordDisplay();

                // Flash red
                FlashRedAll(diceToFlash);


            }
        }

        // Clean up when form closes
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            StopRound();
            base.OnFormClosing(e);
        }

        private void die1_Click(object sender, EventArgs e)
        {
        }

        private void die2_Click(object sender, EventArgs e)
        {
        }

        private void die3_Click(object sender, EventArgs e)
        {
        }

        private void die5_Click(object sender, EventArgs e)
        {
        }

        private void die6_Click(object sender, EventArgs e)
        {
        }

        private void die7_Click(object sender, EventArgs e)
        {
        }

        private void die8_Click(object sender, EventArgs e)
        {
        }

        private void lblScore_Click(object sender, EventArgs e)
        {

        }
    }
}
