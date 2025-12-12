namespace Boggle_Project
{
    partial class SingleOrMulti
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
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.SinglePlayer = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.SinglePlayer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // SinglePlayer
            // 
            this.SinglePlayer.Image = global::Boggle_Project.Properties.Resources.Untitled_design__1_;
            this.SinglePlayer.Location = new System.Drawing.Point(37, 35);
            this.SinglePlayer.Name = "SinglePlayer";
            this.SinglePlayer.Size = new System.Drawing.Size(444, 419);
            this.SinglePlayer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.SinglePlayer.TabIndex = 0;
            this.SinglePlayer.TabStop = false;
            this.SinglePlayer.Click += new System.EventHandler(this.SinglePlayer_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Boggle_Project.Properties.Resources.Untitled_design__2_;
            this.pictureBox1.Location = new System.Drawing.Point(626, 445);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(461, 399);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.MultiPlayer_Click);
            // 
            // SingleOrMulti
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = global::Boggle_Project.Properties.Resources.Untitled_design;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1144, 872);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.SinglePlayer);
            this.Name = "SingleOrMulti";
            this.Text = "Choose Opponent";
            ((System.ComponentModel.ISupportInitialize)(this.SinglePlayer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox SinglePlayer;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}