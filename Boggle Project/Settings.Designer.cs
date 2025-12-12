namespace Boggle_Project
{
    partial class frmSettings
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSettings));
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnCustom = new System.Windows.Forms.Button();
            this.btn6MIN = new System.Windows.Forms.Button();
            this.btn12MIN = new System.Windows.Forms.Button();
            this.btn3MIN = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(124, 168);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(835, 58);
            this.label2.TabIndex = 2;
            this.label2.Text = "Enter how long you want each round";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.BackgroundImage = global::Boggle_Project.Properties.Resources.images1;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(406, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(339, 164);
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // btnBack
            // 
            this.btnBack.BackgroundImage = global::Boggle_Project.Properties.Resources._251451_200;
            this.btnBack.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnBack.Location = new System.Drawing.Point(421, 818);
            this.btnBack.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(290, 189);
            this.btnBack.TabIndex = 7;
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.BtnBack_Click);
            // 
            // btnCustom
            // 
            this.btnCustom.BackColor = System.Drawing.Color.White;
            this.btnCustom.BackgroundImage = global::Boggle_Project.Properties.Resources.images;
            this.btnCustom.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnCustom.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCustom.Location = new System.Drawing.Point(712, 551);
            this.btnCustom.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCustom.Name = "btnCustom";
            this.btnCustom.Size = new System.Drawing.Size(266, 194);
            this.btnCustom.TabIndex = 6;
            this.btnCustom.UseVisualStyleBackColor = false;
            // 
            // btn6MIN
            // 
            this.btn6MIN.BackColor = System.Drawing.Color.White;
            this.btn6MIN.BackgroundImage = global::Boggle_Project.Properties.Resources.wmremove_transformed_medium;
            this.btn6MIN.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn6MIN.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn6MIN.Location = new System.Drawing.Point(712, 271);
            this.btn6MIN.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn6MIN.Name = "btn6MIN";
            this.btn6MIN.Size = new System.Drawing.Size(266, 228);
            this.btn6MIN.TabIndex = 5;
            this.btn6MIN.UseVisualStyleBackColor = false;
            // 
            // btn12MIN
            // 
            this.btn12MIN.BackgroundImage = global::Boggle_Project.Properties.Resources.wmremove_transformed_easy;
            this.btn12MIN.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn12MIN.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn12MIN.Location = new System.Drawing.Point(179, 271);
            this.btn12MIN.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn12MIN.Name = "btn12MIN";
            this.btn12MIN.Size = new System.Drawing.Size(255, 202);
            this.btn12MIN.TabIndex = 5;
            this.btn12MIN.UseVisualStyleBackColor = true;
            // 
            // btn3MIN
            // 
            this.btn3MIN.BackgroundImage = global::Boggle_Project.Properties.Resources.wmremove_transformed_hard;
            this.btn3MIN.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn3MIN.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn3MIN.Location = new System.Drawing.Point(179, 555);
            this.btn3MIN.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn3MIN.Name = "btn3MIN";
            this.btn3MIN.Size = new System.Drawing.Size(255, 202);
            this.btn3MIN.TabIndex = 4;
            this.btn3MIN.UseVisualStyleBackColor = true;
            // 
            // frmSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(1138, 1075);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnCustom);
            this.Controls.Add(this.btn6MIN);
            this.Controls.Add(this.btn12MIN);
            this.Controls.Add(this.btn3MIN);
            this.Controls.Add(this.label2);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frmSettings";
            this.Text = "Settings";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn3MIN;
        private System.Windows.Forms.Button btn12MIN;
        private System.Windows.Forms.Button btn6MIN;
        private System.Windows.Forms.Button btnCustom;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}