namespace Boggle_Project
{
    partial class Game
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            // If disposing is true, the method was called explicitly (e.g., via Dispose()).
            // In that case, it's safe and necessary to dispose managed resources.
            if (disposing && (components != null))
            {
                // The `components` container holds designer-created components (controls, timers, etc.).
                // Disposing it ensures those child components release handles, stop timers, and free other managed resources.
                components.Dispose();
            }

            // Always call the base class Dispose to allow it to clean up native/unmanaged resources
            // and any cleanup it needs to perform regardless of the disposing flag.
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Game));
            this.die1 = new System.Windows.Forms.Button();
            this.die2 = new System.Windows.Forms.Button();
            this.die7 = new System.Windows.Forms.Button();
            this.die3 = new System.Windows.Forms.Button();
            this.die6 = new System.Windows.Forms.Button();
            this.die4 = new System.Windows.Forms.Button();
            this.die8 = new System.Windows.Forms.Button();
            this.die5 = new System.Windows.Forms.Button();
            this.die9 = new System.Windows.Forms.Button();
            this.die12 = new System.Windows.Forms.Button();
            this.die10 = new System.Windows.Forms.Button();
            this.die11 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.die15 = new System.Windows.Forms.Button();
            this.die14 = new System.Windows.Forms.Button();
            this.die16 = new System.Windows.Forms.Button();
            this.die13 = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.Timer_label = new System.Windows.Forms.Label();
            this.timer_show = new System.Windows.Forms.Label();
            this.Enterbtn = new System.Windows.Forms.Button();
            this.Backbtn = new System.Windows.Forms.Button();
            this.Entered_Text = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.Refreshbtn = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // die1
            // 
            this.die1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.die1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.die1.Location = new System.Drawing.Point(16, 37);
            this.die1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.die1.Name = "die1";
            this.die1.Size = new System.Drawing.Size(218, 183);
            this.die1.TabIndex = 2;
            this.die1.Text = "W";
            this.die1.UseVisualStyleBackColor = false;
            this.die1.Click += new System.EventHandler(this.die1_Click);
            // 
            // die2
            // 
            this.die2.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.die2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.die2.Location = new System.Drawing.Point(278, 37);
            this.die2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.die2.Name = "die2";
            this.die2.Size = new System.Drawing.Size(218, 183);
            this.die2.TabIndex = 3;
            this.die2.Text = "S";
            this.die2.UseVisualStyleBackColor = false;
            this.die2.Click += new System.EventHandler(this.die2_Click);
            // 
            // die7
            // 
            this.die7.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.die7.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.die7.Location = new System.Drawing.Point(561, 276);
            this.die7.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.die7.Name = "die7";
            this.die7.Size = new System.Drawing.Size(218, 183);
            this.die7.TabIndex = 4;
            this.die7.Text = "L";
            this.die7.UseVisualStyleBackColor = false;
            this.die7.Click += new System.EventHandler(this.die7_Click);
            // 
            // die3
            // 
            this.die3.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.die3.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.die3.Location = new System.Drawing.Point(561, 37);
            this.die3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.die3.Name = "die3";
            this.die3.Size = new System.Drawing.Size(218, 183);
            this.die3.TabIndex = 4;
            this.die3.Text = "C";
            this.die3.UseVisualStyleBackColor = false;
            this.die3.Click += new System.EventHandler(this.die3_Click);
            // 
            // die6
            // 
            this.die6.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.die6.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.die6.Location = new System.Drawing.Point(278, 276);
            this.die6.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.die6.Name = "die6";
            this.die6.Size = new System.Drawing.Size(218, 183);
            this.die6.TabIndex = 5;
            this.die6.Text = "T";
            this.die6.UseVisualStyleBackColor = false;
            this.die6.Click += new System.EventHandler(this.die6_Click);
            // 
            // die4
            // 
            this.die4.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.die4.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.die4.Location = new System.Drawing.Point(843, 37);
            this.die4.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.die4.Name = "die4";
            this.die4.Size = new System.Drawing.Size(218, 183);
            this.die4.TabIndex = 5;
            this.die4.Text = "G";
            this.die4.UseVisualStyleBackColor = false;
            this.die4.Click += new System.EventHandler(this.die4_Click);
            // 
            // die8
            // 
            this.die8.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.die8.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.die8.Location = new System.Drawing.Point(843, 276);
            this.die8.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.die8.Name = "die8";
            this.die8.Size = new System.Drawing.Size(218, 183);
            this.die8.TabIndex = 6;
            this.die8.Text = "P";
            this.die8.UseVisualStyleBackColor = false;
            this.die8.Click += new System.EventHandler(this.die8_Click);
            // 
            // die5
            // 
            this.die5.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.die5.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.die5.Location = new System.Drawing.Point(16, 276);
            this.die5.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.die5.Name = "die5";
            this.die5.Size = new System.Drawing.Size(218, 183);
            this.die5.TabIndex = 7;
            this.die5.Text = "D";
            this.die5.UseVisualStyleBackColor = false;
            this.die5.Click += new System.EventHandler(this.die5_Click);
            // 
            // die9
            // 
            this.die9.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.die9.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.die9.Location = new System.Drawing.Point(16, 520);
            this.die9.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.die9.Name = "die9";
            this.die9.Size = new System.Drawing.Size(218, 183);
            this.die9.TabIndex = 8;
            this.die9.Text = "B";
            this.die9.UseVisualStyleBackColor = false;
            // 
            // die12
            // 
            this.die12.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.die12.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.die12.Location = new System.Drawing.Point(843, 520);
            this.die12.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.die12.Name = "die12";
            this.die12.Size = new System.Drawing.Size(218, 183);
            this.die12.TabIndex = 9;
            this.die12.Text = "F";
            this.die12.UseVisualStyleBackColor = false;
            // 
            // die10
            // 
            this.die10.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.die10.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.die10.Location = new System.Drawing.Point(278, 520);
            this.die10.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.die10.Name = "die10";
            this.die10.Size = new System.Drawing.Size(218, 183);
            this.die10.TabIndex = 9;
            this.die10.Text = "A";
            this.die10.UseVisualStyleBackColor = false;
            // 
            // die11
            // 
            this.die11.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.die11.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.die11.Location = new System.Drawing.Point(561, 520);
            this.die11.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.die11.Name = "die11";
            this.die11.Size = new System.Drawing.Size(218, 183);
            this.die11.TabIndex = 10;
            this.die11.Text = "H";
            this.die11.UseVisualStyleBackColor = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.die15);
            this.groupBox1.Controls.Add(this.die14);
            this.groupBox1.Controls.Add(this.die16);
            this.groupBox1.Controls.Add(this.die13);
            this.groupBox1.Controls.Add(this.die11);
            this.groupBox1.Controls.Add(this.die10);
            this.groupBox1.Controls.Add(this.die12);
            this.groupBox1.Controls.Add(this.die9);
            this.groupBox1.Controls.Add(this.die5);
            this.groupBox1.Controls.Add(this.die8);
            this.groupBox1.Controls.Add(this.die4);
            this.groupBox1.Controls.Add(this.die6);
            this.groupBox1.Controls.Add(this.die3);
            this.groupBox1.Controls.Add(this.die7);
            this.groupBox1.Controls.Add(this.die2);
            this.groupBox1.Controls.Add(this.die1);
            this.groupBox1.Location = new System.Drawing.Point(25, 38);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Size = new System.Drawing.Size(1082, 954);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Enter += new System.EventHandler(this.GroupBox1_Enter);
            // 
            // die15
            // 
            this.die15.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.die15.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.die15.Location = new System.Drawing.Point(561, 761);
            this.die15.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.die15.Name = "die15";
            this.die15.Size = new System.Drawing.Size(218, 183);
            this.die15.TabIndex = 14;
            this.die15.Text = "H";
            this.die15.UseVisualStyleBackColor = false;
            this.die15.Click += new System.EventHandler(this.die15_Click);
            // 
            // die14
            // 
            this.die14.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.die14.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.die14.Location = new System.Drawing.Point(278, 761);
            this.die14.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.die14.Name = "die14";
            this.die14.Size = new System.Drawing.Size(218, 183);
            this.die14.TabIndex = 12;
            this.die14.Text = "A";
            this.die14.UseVisualStyleBackColor = false;
            this.die14.Click += new System.EventHandler(this.die14_Click);
            // 
            // die16
            // 
            this.die16.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.die16.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.die16.Location = new System.Drawing.Point(843, 761);
            this.die16.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.die16.Name = "die16";
            this.die16.Size = new System.Drawing.Size(218, 183);
            this.die16.TabIndex = 13;
            this.die16.Text = "F";
            this.die16.UseVisualStyleBackColor = false;
            this.die16.Click += new System.EventHandler(this.die16_Click);
            // 
            // die13
            // 
            this.die13.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.die13.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.die13.Location = new System.Drawing.Point(16, 761);
            this.die13.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.die13.Name = "die13";
            this.die13.Size = new System.Drawing.Size(218, 183);
            this.die13.TabIndex = 11;
            this.die13.Text = "B";
            this.die13.UseVisualStyleBackColor = false;
            this.die13.Click += new System.EventHandler(this.die13_Click);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.Timer1_Tick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1119, 314);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 20);
            this.label1.TabIndex = 12;
            this.label1.Click += new System.EventHandler(this.Label1_Click);
            // 
            // Timer_label
            // 
            this.Timer_label.AutoSize = true;
            this.Timer_label.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Timer_label.Location = new System.Drawing.Point(1115, 9);
            this.Timer_label.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Timer_label.Name = "Timer_label";
            this.Timer_label.Size = new System.Drawing.Size(132, 46);
            this.Timer_label.TabIndex = 13;
            this.Timer_label.Text = "Timer:";
            this.Timer_label.Click += new System.EventHandler(this.Label2_Click);
            // 
            // timer_show
            // 
            this.timer_show.AutoSize = true;
            this.timer_show.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.timer_show.Location = new System.Drawing.Point(1255, 9);
            this.timer_show.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.timer_show.Name = "timer_show";
            this.timer_show.Size = new System.Drawing.Size(119, 46);
            this.timer_show.TabIndex = 14;
            this.timer_show.Text = "00:00";
            this.timer_show.Click += new System.EventHandler(this.label3_Click);
            // 
            // Enterbtn
            // 
            this.Enterbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.Enterbtn.Location = new System.Drawing.Point(1135, 485);
            this.Enterbtn.Name = "Enterbtn";
            this.Enterbtn.Size = new System.Drawing.Size(239, 67);
            this.Enterbtn.TabIndex = 15;
            this.Enterbtn.Text = "Enter";
            this.Enterbtn.UseVisualStyleBackColor = false;
            this.Enterbtn.Click += new System.EventHandler(this.button13_Click);
            // 
            // Backbtn
            // 
            this.Backbtn.BackColor = System.Drawing.Color.White;
            this.Backbtn.BackgroundImage = global::Boggle_Project.Properties.Resources._251451_200;
            this.Backbtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.Backbtn.Location = new System.Drawing.Point(1135, 809);
            this.Backbtn.Name = "Backbtn";
            this.Backbtn.Size = new System.Drawing.Size(239, 173);
            this.Backbtn.TabIndex = 18;
            this.Backbtn.UseVisualStyleBackColor = false;
            this.Backbtn.Click += new System.EventHandler(this.button13_Click_1);
            // 
            // Entered_Text
            // 
            this.Entered_Text.AutoSize = true;
            this.Entered_Text.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Entered_Text.Location = new System.Drawing.Point(1176, 358);
            this.Entered_Text.Name = "Entered_Text";
            this.Entered_Text.Size = new System.Drawing.Size(0, 36);
            this.Entered_Text.TabIndex = 20;
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.Location = new System.Drawing.Point(1156, 96);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(59, 20);
            this.lblScore.TabIndex = 21;
            this.lblScore.Text = "Score: ";
            this.lblScore.Click += new System.EventHandler(this.lblScore_Click);
            // 
            // Refreshbtn
            // 
            this.Refreshbtn.BackgroundImage = global::Boggle_Project.Properties.Resources.REFRESH;
            this.Refreshbtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.Refreshbtn.Location = new System.Drawing.Point(1136, 163);
            this.Refreshbtn.Name = "Refreshbtn";
            this.Refreshbtn.Size = new System.Drawing.Size(238, 95);
            this.Refreshbtn.TabIndex = 19;
            this.Refreshbtn.UseVisualStyleBackColor = true;
            // 
            // Game
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1416, 1006);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.Entered_Text);
            this.Controls.Add(this.Refreshbtn);
            this.Controls.Add(this.Backbtn);
            this.Controls.Add(this.Enterbtn);
            this.Controls.Add(this.timer_show);
            this.Controls.Add(this.Timer_label);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Game";
            this.Text = "Woggle\'s Boggle";
            this.Load += new System.EventHandler(this.Game_Load);
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        
        private System.Windows.Forms.Button die1;
        private System.Windows.Forms.Button die2;
        private System.Windows.Forms.Button die7;
        private System.Windows.Forms.Button die3;
        private System.Windows.Forms.Button die4;
        private System.Windows.Forms.Button die8;
        private System.Windows.Forms.Button die5;
        private System.Windows.Forms.Button die9;
        private System.Windows.Forms.Button die12;
        private System.Windows.Forms.Button die10;
        private System.Windows.Forms.Button die11;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label Timer_label;
        private System.Windows.Forms.Label timer_show;
        private System.Windows.Forms.Button Enterbtn;
        private System.Windows.Forms.Button Backbtn;
        private System.Windows.Forms.Button Refreshbtn;
        private System.Windows.Forms.Button die6;
        private System.Windows.Forms.Button die15;
        private System.Windows.Forms.Button die14;
        private System.Windows.Forms.Button die16;
        private System.Windows.Forms.Button die13;
        private System.Windows.Forms.Label Entered_Text;
        private System.Windows.Forms.Label lblScore;
    }
}