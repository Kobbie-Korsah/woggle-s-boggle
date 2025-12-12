using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using System.Threading;

namespace Boggle_Project
{
    public partial class MultiplayerGame : Form
    {
        // References to navigate between forms.
        SingleOrMulti singleOrMultiForm;
        frmMenu menuForm;

        // Core round/game state.
        private int remainingSeconds;
        private readonly Random rng = new Random();
        private Button[] diceButtons;
        private Dictionary<Button, Point> buttonCoords;
        private List<Button> selectedDice = new List<Button>();
        private readonly HashSet<string> validWords = DictionaryProvider.ValidWords;

        // Separate used words for each player to block duplicates per person
        private HashSet<string> player1UsedWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private HashSet<string> player2UsedWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        private Button lastClicked = null;
        private readonly int gridSize = 4;
        private const int MIN_WORD_LENGTH = 3;

        // Player scores - accumulated quietly until the end-of-round reveal
        private int player1Score = 0;
        private int player2Score = 0;

        // Store words with points for the final summary window
        private List<string> player1WordsWithPoints = new List<string>();
        private List<string> player2WordsWithPoints = new List<string>();

        // Network variables for simple host/join TCP pairing
        private TcpListener server;
        private TcpClient client;
        private NetworkStream stream;
        private Thread listenThread;
        private bool isHost = false;
        private bool isConnected = false;
        private bool isPlayer1Turn = true; // Track whose turn it is

        // Round management counters
        private int currentRound = 1;
        private int totalRounds = 3;
        private bool roundInProgress = false;
        
        // Message buffering for TCP stream
        private StringBuilder messageBuffer = new StringBuilder();

        public MultiplayerGame()
        {
            InitializeComponent();
            InitializeDiceHelpers();
        }

        public MultiplayerGame(SingleOrMulti singleOrMultiFormReference, frmMenu menuFormReference)
        {
            InitializeComponent();
            singleOrMultiForm = singleOrMultiFormReference;
            menuForm = menuFormReference;
            InitializeDiceHelpers();
        }

        private void InitializeDiceHelpers()
        {
            // Collect dice buttons, build adjacency map, and hook clicks.
            diceButtons = new[]
            {
                MultiDice1, MultiDice2, MultiDice3, MultiDice4,
                MultiDice5, MultiDice6, MultiDice7, MultiDice8,
                MultiDice9, MultiDice10, MultiDice11, MultiDice12,
                MultiDice13, MultiDice14, MultiDice15, MultiDice16
            };
            BuildDiceCoordinateMap();

            foreach (var btn in diceButtons)
            {
                btn.Click -= Die_Click;
                btn.Click += Die_Click;
                btn.Enabled = false;
            }

            // Wire timer
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;

            // Initialize displays
            UpdateScoreDisplay();
            UpdateWordDisplay();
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

        private void MultiplayerGame_Load(object sender, EventArgs e)
        {
             // Show connection dialog when form loads
            ShowConnectionDialog();
        }

        private void ShowConnectionDialog()
        {
            // Screenshot 15 (lines 124-223): Host/join dialog and handlers.
            // Ask whether this player will host or join, or cancel back to menu.
            DialogResult result = MessageBox.Show(
                "Do you want to HOST a game?\n\nYES = Host Game\nNO = Join Game",
                "Multiplayer Setup",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                HostGame();
            }
            else if (result == DialogResult.No)
            {
                JoinGame();
            }
            else
            {
                // Cancel - go back
                BackButton_Click(null, null);
            }
        }

        private void HostGame()
        {
            try
            {
                // Host becomes Player 1 and waits for a client on port 5000.
                isHost = true;
                isPlayer1Turn = true; // Host is Player 1

                string localIP = GetLocalIPAddress();

                server = new TcpListener(IPAddress.Any, 5000);
                server.Start();

                MessageBox.Show($"Hosting game!\n\nYour IP Address: {localIP}\nPort: 5000\n\nYou are PLAYER 1\n\nWaiting for Player 2 to join...",
                    "Hosting", MessageBoxButtons.OK, MessageBoxIcon.Information);

                listenThread = new Thread(WaitForConnection);
                listenThread.IsBackground = true;
                listenThread.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error hosting game: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void JoinGame()
        {
            try
            {
                // Prompt for host IP and connect as Player 2.
                isHost = false;
                isPlayer1Turn = false; // Joining player is Player 2

                IPAddress resolvedAddress;
                while (true)
                {
                    string hostIP = ShowInputDialog("Enter the host's IP address:", "Join Game", "192.168.1.1");

                    if (string.IsNullOrWhiteSpace(hostIP))
                    {
                        BackButton_Click(null, null);
                        return;
                    }

                    if (TryResolveHostAddress(hostIP, out resolvedAddress))
                    {
                        break;
                    }

                    MessageBox.Show("Please enter a valid IPv4 address (for example 192.168.1.25 or 127.0.0.1).",
                        "Invalid IP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                client = new TcpClient();
                client.Connect(resolvedAddress, 5000);
                stream = client.GetStream();
                isConnected = true;
                messageBuffer.Clear(); // Clear buffer for new connection

                MessageBox.Show("Connected to host!\n\nYou are PLAYER 2\n\nWaiting for game to start...",
                    "Connected", MessageBoxButtons.OK, MessageBoxIcon.Information);

                listenThread = new Thread(ListenForMessages);
                listenThread.IsBackground = true;
                listenThread.Start();

                // Small delay to ensure connection is fully established
                Thread.Sleep(100);
                SendMessage("READY");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error joining game: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                BackButton_Click(null, null);
            }
        }

        private bool TryResolveHostAddress(string userInput, out IPAddress ipAddress)
        {
            ipAddress = null;

            if (string.IsNullOrWhiteSpace(userInput))
            {
                return false;
            }

            string trimmed = userInput.Trim();

            if (string.Equals(trimmed, "localhost", StringComparison.OrdinalIgnoreCase))
            {
                ipAddress = IPAddress.Loopback;
                return true;
            }

            Match match = Regex.Match(trimmed, @"\b\d{1,3}(\.\d{1,3}){3}\b");
            string candidate = match.Success ? match.Value : trimmed;

            return IPAddress.TryParse(candidate, out ipAddress);
        }

        // Simple input dialog
        private string ShowInputDialog(string text, string caption, string defaultValue)
        {
            Form prompt = new Form()
            {
                Width = 400,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterScreen,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label textLabel = new Label() { Left = 20, Top = 20, Width = 350, Text = text };
            TextBox textBox = new TextBox() { Left = 20, Top = 50, Width = 350, Text = defaultValue };
            Button confirmation = new Button() { Text = "OK", Left = 200, Width = 80, Top = 80, DialogResult = DialogResult.OK };
            Button cancel = new Button() { Text = "Cancel", Left = 290, Width = 80, Top = 80, DialogResult = DialogResult.Cancel };

            confirmation.Click += (sender, e) => { prompt.Close(); };
            cancel.Click += (sender, e) => { prompt.Close(); };

            prompt.Controls.Add(textLabel);
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(cancel);
            prompt.AcceptButton = confirmation;
            prompt.CancelButton = cancel;

            return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : "";
        }

        private void WaitForConnection()
        {
            try
            {
                client = server.AcceptTcpClient();
                stream = client.GetStream();
                isConnected = true;
                messageBuffer.Clear(); // Clear buffer for new connection

                Invoke(new Action(() =>
                {
                    MessageBox.Show("Player 2 connected!\n\nStarting game...",
                        "Connected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    StartGame();
                }));

                ListenForMessages();
            }
            catch (Exception ex)
            {
                if (isConnected)
                {
                    Invoke(new Action(() =>
                    {
                        MessageBox.Show($"Connection error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        DisconnectGame();
                    }));
                }
            }
        }

        private void ListenForMessages()
        {
            try
            {
                byte[] buffer = new byte[2048];
                while (isConnected && stream != null)
                {
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    // Append received data to buffer
                    messageBuffer.Append(Encoding.UTF8.GetString(buffer, 0, bytesRead));

                    // Process complete messages (delimited by newline)
                    string bufferContent = messageBuffer.ToString();
                    int newlineIndex;
                    while ((newlineIndex = bufferContent.IndexOf('\n')) >= 0)
                    {
                        string completeMessage = bufferContent.Substring(0, newlineIndex).Trim();
                        if (!string.IsNullOrEmpty(completeMessage))
                        {
                            ProcessMessage(completeMessage);
                        }
                        bufferContent = bufferContent.Substring(newlineIndex + 1);
                        messageBuffer.Clear();
                        messageBuffer.Append(bufferContent);
                    }
                }
            }
            catch (Exception ex)
            {
                if (isConnected)
                {
                    Invoke(new Action(() =>
                    {
                        MessageBox.Show($"Connection lost: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        DisconnectGame();
                    }));
                }
            }
        }

        private void ProcessMessage(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;

            try
            {
                string[] parts = message.Split('|');
                if (parts.Length == 0)
                    return;

                string command = parts[0];

                Invoke(new Action(() =>
                {
                    try
                    {
                        switch (command)
                        {
                            case "READY":
                                if (isHost)
                                {
                                    StartGame();
                                }
                                break;

                            case "START":
                                if (parts.Length >= 3 && int.TryParse(parts[2], out int round))
                                {
                                    string[] diceLetters = parts[1].Split(',');
                                    currentRound = round;
                                    SetDiceLetters(diceLetters);
                                    StartRound();
                                }
                                break;

                            case "WORD":
                                if (parts.Length >= 4 &&
                                    int.TryParse(parts[2], out int points) &&
                                    bool.TryParse(parts[3], out bool isP1))
                                {
                                    string word = parts[1];

                                    if (isP1)
                                    {
                                        player1UsedWords.Add(word);
                                        player1Score += points;
                                        player1WordsWithPoints.Add($"{word} (+{points})");
                                    }
                                    else
                                    {
                                        player2UsedWords.Add(word);
                                        player2Score += points;
                                        player2WordsWithPoints.Add($"{word} (+{points})");
                                    }
                                    UpdateScoreDisplay();
                                }
                                break;

                            case "ROUNDEND":
                                if (!roundInProgress)
                                {
                                    NextRoundOrEndGame();
                                }
                                break;

                            case "FINALSCORES":
                                if (parts.Length >= 5 &&
                                    int.TryParse(parts[1], out int p1Score) &&
                                    int.TryParse(parts[2], out int p2Score))
                                {
                                    string[] p1Words = parts[3].Split(';');
                                    string[] p2Words = parts[4].Split(';');

                                    player1Score = p1Score;
                                    player2Score = p2Score;

                                    player1WordsWithPoints.Clear();
                                    player2WordsWithPoints.Clear();

                                    foreach (string w in p1Words)
                                    {
                                        if (!string.IsNullOrEmpty(w))
                                            player1WordsWithPoints.Add(w);
                                    }
                                    foreach (string w in p2Words)
                                    {
                                        if (!string.IsNullOrEmpty(w))
                                            player2WordsWithPoints.Add(w);
                                    }

                                    ShowFinalResults();
                                }
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log error but don't crash - malformed message
                        System.Diagnostics.Debug.WriteLine($"Error processing message '{message}': {ex.Message}");
                    }
                }));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error parsing message '{message}': {ex.Message}");
            }
        }

        private void SendMessage(string message)
        {
            try
            {
                if (stream != null && isConnected)
                {
                    // Add newline delimiter for message framing
                    string framedMessage = message + "\n";
                    byte[] data = Encoding.UTF8.GetBytes(framedMessage);
                    stream.Write(data, 0, data.Length);
                    stream.Flush(); // Ensure message is sent immediately
                }
            }
            catch (Exception ex)
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() =>
                    {
                        MessageBox.Show($"Error sending message: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }));
                }
                else
                {
                    MessageBox.Show($"Error sending message: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void StartGame()
        {
            // Reset scores/words and begin with round 1 (host drives start).
            currentRound = 1;
            totalRounds = GameSettings.TotalRounds > 0 ? GameSettings.TotalRounds : 3;
            player1Score = 0;
            player2Score = 0;
            player1WordsWithPoints.Clear();
            player2WordsWithPoints.Clear();
            player1UsedWords.Clear();
            player2UsedWords.Clear();

            if (isHost)
            {
                StartNewRound();
            }
        }

        private void StartNewRound()
        {
            if (isHost)
            {
                // Host rolls fresh dice letters and broadcasts them before starting.
                string[] diceLetters = new string[16];
                for (int i = 0; i < 16; i++)
                {
                    char c = (char)('A' + rng.Next(26));
                    diceLetters[i] = (c == 'Q') ? "Qu" : c.ToString();
                }

                SendMessage($"START|{string.Join(",", diceLetters)}|{currentRound}");
                SetDiceLetters(diceLetters);
                StartRound();
            }
        }

        private void SetDiceLetters(string[] letters)
        {
            for (int i = 0; i < diceButtons.Length && i < letters.Length; i++)
            {
                diceButtons[i].Text = letters[i];
            }
        }

        private void StartRound()
        {
            // Prepare UI for a new timed round and clear per-round word lists.
            roundInProgress = true;
            remainingSeconds = GameSettings.RoundDurationSeconds > 0 ? GameSettings.RoundDurationSeconds : 3 * 60;

            // Clear round-specific data
            player1UsedWords.Clear();
            player2UsedWords.Clear();

            foreach (var btn in diceButtons)
            {
                btn.Enabled = true;
                btn.BackColor = SystemColors.Control;
            }

            timer.Start();
            UpdateTimerDisplay();
            UpdateScoreDisplay();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            // Count down once per second; end the round when time expires.
            if (remainingSeconds > 0)
            {
                remainingSeconds--;
                UpdateTimerDisplay();

                if (remainingSeconds == 0)
                {
                    timer.Stop();
                    EndRound();
                }
            }
        }

        private void EndRound()
        {
            roundInProgress = false;

            foreach (var btn in diceButtons)
            {
                btn.Enabled = false;
            }

            SendMessage("ROUNDEND");

            MessageBox.Show($"Round {currentRound} complete!\n\nWaiting for next round...",
                "Round Over", MessageBoxButtons.OK, MessageBoxIcon.Information);

            NextRoundOrEndGame();
        }

        private void NextRoundOrEndGame()
        {
            if (currentRound < totalRounds)
            {
                currentRound++;

                if (isHost)
                {
                    MessageBox.Show($"Starting Round {currentRound}...", "Next Round", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    StartNewRound();
                }
                else
                {
                    MessageBox.Show($"Waiting for Round {currentRound} to start...", "Next Round", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                string p1Words = string.Join(";", player1WordsWithPoints);
                string p2Words = string.Join(";", player2WordsWithPoints);
                SendMessage($"FINALSCORES|{player1Score}|{player2Score}|{p1Words}|{p2Words}");

                // Small delay to ensure message is sent
                Thread.Sleep(100);
                ShowFinalResults();
            }
        }

        private void ShowFinalResults()
        {
            Form resultsForm = new Form();
            resultsForm.Text = "Game Results";
            resultsForm.Size = new Size(700, 600);
            resultsForm.StartPosition = FormStartPosition.CenterScreen;

            Label titleLabel = new Label();
            if (player1Score > player2Score)
                titleLabel.Text = "PLAYER 1 WINS!";
            else if (player2Score > player1Score)
                titleLabel.Text = "PLAYER 2 WINS!";
            else
                titleLabel.Text = "TIE GAME!";

            titleLabel.Font = new Font("Arial", 24, FontStyle.Bold);
            titleLabel.Location = new Point(200, 20);
            titleLabel.Size = new Size(400, 50);
            resultsForm.Controls.Add(titleLabel);

            Label scoreLabel = new Label();
            scoreLabel.Text = $"Player 1: {player1Score}    Player 2: {player2Score}";
            scoreLabel.Font = new Font("Arial", 14, FontStyle.Bold);
            scoreLabel.Location = new Point(150, 80);
            scoreLabel.Size = new Size(450, 30);
            resultsForm.Controls.Add(scoreLabel);

            // Player 1 words
            Label p1Label = new Label();
            p1Label.Text = "Player 1 Words:";
            p1Label.Font = new Font("Arial", 12, FontStyle.Bold);
            p1Label.Location = new Point(20, 120);
            p1Label.Size = new Size(300, 25);
            resultsForm.Controls.Add(p1Label);

            ListBox p1List = new ListBox();
            p1List.Location = new Point(20, 150);
            p1List.Size = new Size(300, 350);
            foreach (string word in player1WordsWithPoints)
            {
                p1List.Items.Add(word);
            }
            resultsForm.Controls.Add(p1List);

            // Player 2 words
            Label p2Label = new Label();
            p2Label.Text = "Player 2 Words:";
            p2Label.Font = new Font("Arial", 12, FontStyle.Bold);
            p2Label.Location = new Point(360, 120);
            p2Label.Size = new Size(300, 25);
            resultsForm.Controls.Add(p2Label);

            ListBox p2List = new ListBox();
            p2List.Location = new Point(360, 150);
            p2List.Size = new Size(300, 350);
            foreach (string word in player2WordsWithPoints)
            {
                p2List.Items.Add(word);
            }
            resultsForm.Controls.Add(p2List);

            Button closeBtn = new Button();
            closeBtn.Text = "Close";
            closeBtn.Location = new Point(300, 520);
            closeBtn.Size = new Size(100, 35);
            closeBtn.Click += (s, e) => resultsForm.Close();
            resultsForm.Controls.Add(closeBtn);

            resultsForm.ShowDialog();
        }

        private void UpdateTimerDisplay()
        {
            int m = remainingSeconds / 60;
            int s = remainingSeconds % 60;
            Timerlbl.Text = $"Time: {m:00}:{s:00}";
        }

        private void UpdateScoreDisplay()
        {
            // Show word counts only, not scores
            Player1_Score.Text = $"Words: {player1UsedWords.Count}";
            Player2_Score.Text = $"Words: {player2UsedWords.Count}";
        }

        private void UpdateWordDisplay()
        {
            StringBuilder word = new StringBuilder();
            foreach (var btn in selectedDice)
            {
                word.Append(btn.Text);
            }

            if (isPlayer1Turn)
            {
                Player1_EnteredWord.Text = word.ToString();
            }
            else
            {
                Player2_EnteredWord.Text = word.ToString();
            }
        }

        private bool AreAdjacent(Button a, Button b)
        {
            if (a == null || b == null) return true;

            if (!buttonCoords.TryGetValue(a, out Point coordA) ||
                !buttonCoords.TryGetValue(b, out Point coordB))
            {
                return false;
            }

            return Math.Abs(coordA.X - coordB.X) <= 1 && Math.Abs(coordA.Y - coordB.Y) <= 1;
        }

        private void Die_Click(object sender, EventArgs e)
        {
            Button clicked = sender as Button;

            if (selectedDice.Contains(clicked))
            {
                int index = selectedDice.IndexOf(clicked);
                for (int i = index; i < selectedDice.Count; i++)
                {
                    selectedDice[i].BackColor = SystemColors.Control;
                }
                selectedDice.RemoveRange(index, selectedDice.Count - index);
                lastClicked = selectedDice.Count > 0 ? selectedDice[selectedDice.Count - 1] : null;
                UpdateWordDisplay();
                return;
            }

            if (!AreAdjacent(lastClicked, clicked))
            {
                FlashRed(clicked);
                return;
            }

            clicked.BackColor = Color.LightGreen;
            selectedDice.Add(clicked);
            lastClicked = clicked;
            UpdateWordDisplay();
        }

        // Simulate Enter button with Space key or add an actual Enter button
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter || keyData == Keys.Space)
            {
                SubmitWord();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void SubmitWord()
        {
            // Validate current selection (length, duplicate, dictionary) and share it over the network.
            // Check if round is in progress
            if (!roundInProgress)
            {
                MessageBox.Show("Round is not in progress!", "Wait", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedDice.Count == 0)
            {
                MessageBox.Show("Please select some letters first!", "No Word", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            StringBuilder word = new StringBuilder();
            foreach (var btn in selectedDice)
            {
                word.Append(btn.Text);
            }

            string submittedWord = word.ToString().ToUpper();

            if (submittedWord.Length < MIN_WORD_LENGTH)
            {
                FlashRedAll(selectedDice);
                ClearSelection();
                return;
            }

            HashSet<string> currentUsedWords = isPlayer1Turn ? player1UsedWords : player2UsedWords;

            if (currentUsedWords.Contains(submittedWord))
            {
                FlashRedAll(selectedDice);
                ClearSelection();
                MessageBox.Show("Already used!", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (validWords.Contains(submittedWord))
            {
                int points = CalculatePoints(submittedWord);

                if (isPlayer1Turn)
                {
                    player1Score += points;
                    player1UsedWords.Add(submittedWord);
                    player1WordsWithPoints.Add($"{submittedWord} (+{points})");
                }
                else
                {
                    player2Score += points;
                    player2UsedWords.Add(submittedWord);
                    player2WordsWithPoints.Add($"{submittedWord} (+{points})");
                }

                UpdateScoreDisplay();
                SendMessage($"WORD|{submittedWord}|{points}|{isPlayer1Turn}");

                FlashGreen(selectedDice);
                ClearSelection();
            }
            else
            {
                FlashRedAll(selectedDice);
                ClearSelection();
            }
        }

        private int CalculatePoints(string word)
        {
            int length = word.Length;
            if (length < 3) return 0;
            if (length == 3 || length == 4) return 1;
            if (length == 5) return 2;
            if (length == 6) return 3;
            if (length == 7) return 5;
            return 11;
        }

        private void ClearSelection()
        {
            foreach (var btn in selectedDice)
            {
                btn.BackColor = SystemColors.Control;
            }
            selectedDice.Clear();
            lastClicked = null;
            UpdateWordDisplay();
        }

        private void FlashRed(Button btn)
        {
            btn.BackColor = Color.Red;
            System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
            t.Interval = 300;
            t.Tick += (s, e) => { btn.BackColor = SystemColors.Control; t.Stop(); t.Dispose(); };
            t.Start();
        }

        private void FlashGreen(List<Button> buttons)
        {
            var copy = new List<Button>(buttons);
            foreach (var btn in copy) btn.BackColor = Color.LightGreen;
            System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
            t.Interval = 500;
            t.Tick += (s, e) => { foreach (var btn in copy) btn.BackColor = SystemColors.Control; t.Stop(); t.Dispose(); };
            t.Start();
        }

        private void FlashRedAll(List<Button> buttons)
        {
            var copy = new List<Button>(buttons);
            foreach (var btn in copy) btn.BackColor = Color.Red;
            System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
            t.Interval = 500;
            t.Tick += (s, e) => { foreach (var btn in copy) btn.BackColor = SystemColors.Control; t.Stop(); t.Dispose(); };
            t.Start();
        }

        private string GetLocalIPAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }
            return "127.0.0.1";
        }

        private void DisconnectGame()
        {
            isConnected = false;
            timer?.Stop();
            
            try
            {
                stream?.Close();
            }
            catch { }
            
            try
            {
                client?.Close();
            }
            catch { }
            
            try
            {
                server?.Stop();
            }
            catch { }
            
            messageBuffer.Clear();
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            DisconnectGame();
            if (menuForm != null)
            {
                menuForm.Show();
                this.Hide();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            DisconnectGame();
            base.OnFormClosing(e);
        }

        // Designer event handlers
        private void Dice_Enter(object sender, EventArgs e) { }
        private void MultiDice1_Click(object sender, EventArgs e) { }
        private void MultiDice2_Click(object sender, EventArgs e) { }
        private void MultiDice3_Click(object sender, EventArgs e) { }
        private void MultiDice4_Click(object sender, EventArgs e) { }
        private void MultiDice5_Click(object sender, EventArgs e) { }
        private void MultiDice6_Click(object sender, EventArgs e) { }
        private void MultiDice7_Click(object sender, EventArgs e) { }
        private void MultiDice8_Click(object sender, EventArgs e) { }
        private void MultiDice9_Click(object sender, EventArgs e) { }
        private void MultiDice10_Click(object sender, EventArgs e) { }
        private void MultiDice11_Click(object sender, EventArgs e) { }
        private void MultiDice12_Click(object sender, EventArgs e) { }
        private void MultiDice13_Click(object sender, EventArgs e) { }
        private void MultiDice14_Click(object sender, EventArgs e) { }
        private void MultiDice15_Click(object sender, EventArgs e) { }
        private void MultiDice16_Click(object sender, EventArgs e) { }
    }
}
