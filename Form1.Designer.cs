namespace Snake
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.gbScoreboard = new System.Windows.Forms.GroupBox();
            this.lblScoreboard = new System.Windows.Forms.Label();
            this.btnReset = new System.Windows.Forms.Button();
            this.updateTimer = new System.Windows.Forms.Timer(this.components);
            this.pbGame = new System.Windows.Forms.PictureBox();
            this.rbSingle = new System.Windows.Forms.RadioButton();
            this.rbTwoPlayer = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.speedSlider = new System.Windows.Forms.TrackBar();
            this.btnChangeColour1 = new System.Windows.Forms.Button();
            this.btnChangeColour2 = new System.Windows.Forms.Button();
            this.btnHeadColour1 = new System.Windows.Forms.Button();
            this.btnHeadColour2 = new System.Windows.Forms.Button();
            this.gbScoreboard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbGame)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.speedSlider)).BeginInit();
            this.SuspendLayout();
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(12, 12);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(102, 34);
            this.btnStart.TabIndex = 0;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnPause
            // 
            this.btnPause.Location = new System.Drawing.Point(12, 52);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(102, 31);
            this.btnPause.TabIndex = 1;
            this.btnPause.Text = "Pause";
            this.btnPause.UseVisualStyleBackColor = true;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            // 
            // gbScoreboard
            // 
            this.gbScoreboard.Controls.Add(this.lblScoreboard);
            this.gbScoreboard.Location = new System.Drawing.Point(12, 200);
            this.gbScoreboard.Name = "gbScoreboard";
            this.gbScoreboard.Size = new System.Drawing.Size(102, 71);
            this.gbScoreboard.TabIndex = 3;
            this.gbScoreboard.TabStop = false;
            this.gbScoreboard.Text = "SCOREBOARD";
            // 
            // lblScoreboard
            // 
            this.lblScoreboard.AutoSize = true;
            this.lblScoreboard.Location = new System.Drawing.Point(6, 16);
            this.lblScoreboard.Name = "lblScoreboard";
            this.lblScoreboard.Size = new System.Drawing.Size(89, 52);
            this.lblScoreboard.TabIndex = 3;
            this.lblScoreboard.Text = "HIGH SCORE 67\nPLAYER 1: 67\nPLAYER 2: 67\nTIES: 67";
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(12, 89);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(102, 34);
            this.btnReset.TabIndex = 6;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // updateTimer
            // 
            this.updateTimer.Interval = 200;
            this.updateTimer.Tick += new System.EventHandler(this.updateTimer_Tick);
            // 
            // pbGame
            // 
            this.pbGame.Location = new System.Drawing.Point(120, 12);
            this.pbGame.Name = "pbGame";
            this.pbGame.Size = new System.Drawing.Size(390, 368);
            this.pbGame.TabIndex = 19;
            this.pbGame.TabStop = false;
            this.pbGame.Paint += new System.Windows.Forms.PaintEventHandler(this.pbGame_Paint);
            // 
            // rbSingle
            // 
            this.rbSingle.AutoSize = true;
            this.rbSingle.BackColor = System.Drawing.Color.Transparent;
            this.rbSingle.Checked = true;
            this.rbSingle.Location = new System.Drawing.Point(6, 19);
            this.rbSingle.Name = "rbSingle";
            this.rbSingle.Size = new System.Drawing.Size(86, 17);
            this.rbSingle.TabIndex = 20;
            this.rbSingle.TabStop = true;
            this.rbSingle.Text = "Single Player";
            this.rbSingle.UseVisualStyleBackColor = false;
            // 
            // rbTwoPlayer
            // 
            this.rbTwoPlayer.AutoSize = true;
            this.rbTwoPlayer.BackColor = System.Drawing.Color.Transparent;
            this.rbTwoPlayer.Location = new System.Drawing.Point(6, 42);
            this.rbTwoPlayer.Name = "rbTwoPlayer";
            this.rbTwoPlayer.Size = new System.Drawing.Size(78, 17);
            this.rbTwoPlayer.TabIndex = 21;
            this.rbTwoPlayer.TabStop = true;
            this.rbTwoPlayer.Text = "Two Player";
            this.rbTwoPlayer.UseVisualStyleBackColor = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbTwoPlayer);
            this.groupBox1.Controls.Add(this.rbSingle);
            this.groupBox1.Location = new System.Drawing.Point(12, 129);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(102, 65);
            this.groupBox1.TabIndex = 22;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Player Modes";
            // 
            // speedSlider
            // 
            this.speedSlider.LargeChange = 1;
            this.speedSlider.Location = new System.Drawing.Point(120, 386);
            this.speedSlider.Name = "speedSlider";
            this.speedSlider.Size = new System.Drawing.Size(390, 45);
            this.speedSlider.TabIndex = 23;
            this.speedSlider.Value = 2;
            this.speedSlider.Scroll += new System.EventHandler(this.speedSlider_Scroll);
            // 
            // btnChangeColour1
            // 
            this.btnChangeColour1.Location = new System.Drawing.Point(12, 277);
            this.btnChangeColour1.Name = "btnChangeColour1";
            this.btnChangeColour1.Size = new System.Drawing.Size(102, 34);
            this.btnChangeColour1.TabIndex = 24;
            this.btnChangeColour1.Text = "Choose Colour Player #1";
            this.btnChangeColour1.UseVisualStyleBackColor = true;
            this.btnChangeColour1.Click += new System.EventHandler(this.btnChangeColour1_Click);
            // 
            // btnChangeColour2
            // 
            this.btnChangeColour2.Location = new System.Drawing.Point(12, 317);
            this.btnChangeColour2.Name = "btnChangeColour2";
            this.btnChangeColour2.Size = new System.Drawing.Size(102, 34);
            this.btnChangeColour2.TabIndex = 25;
            this.btnChangeColour2.Text = "Choose Colour Player #2";
            this.btnChangeColour2.UseVisualStyleBackColor = true;
            this.btnChangeColour2.Click += new System.EventHandler(this.btnChangeColour2_Click);
            // 
            // btnHeadColour1
            // 
            this.btnHeadColour1.Location = new System.Drawing.Point(12, 357);
            this.btnHeadColour1.Name = "btnHeadColour1";
            this.btnHeadColour1.Size = new System.Drawing.Size(102, 34);
            this.btnHeadColour1.TabIndex = 26;
            this.btnHeadColour1.Text = "Choose Head Colour Player 1";
            this.btnHeadColour1.UseVisualStyleBackColor = true;
            this.btnHeadColour1.Click += new System.EventHandler(this.btnHeadColour1_Click);
            // 
            // btnHeadColour2
            // 
            this.btnHeadColour2.Location = new System.Drawing.Point(12, 397);
            this.btnHeadColour2.Name = "btnHeadColour2";
            this.btnHeadColour2.Size = new System.Drawing.Size(102, 34);
            this.btnHeadColour2.TabIndex = 27;
            this.btnHeadColour2.Text = "Choose Head Colour Player 2";
            this.btnHeadColour2.UseVisualStyleBackColor = true;
            this.btnHeadColour2.Click += new System.EventHandler(this.btnHeadColour2_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(522, 443);
            this.Controls.Add(this.btnHeadColour2);
            this.Controls.Add(this.btnHeadColour1);
            this.Controls.Add(this.btnChangeColour2);
            this.Controls.Add(this.btnChangeColour1);
            this.Controls.Add(this.speedSlider);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.pbGame);
            this.Controls.Add(this.btnPause);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.gbScoreboard);
            this.Controls.Add(this.btnStart);
            this.KeyPreview = true;
            this.Name = "Form1";
            this.Text = "Snake";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            //this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.gbScoreboard.ResumeLayout(false);
            this.gbScoreboard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbGame)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.speedSlider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.GroupBox gbScoreboard;
        private System.Windows.Forms.Label lblScoreboard;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Timer updateTimer;
        private System.Windows.Forms.PictureBox pbGame;
        private System.Windows.Forms.RadioButton rbSingle;
        private System.Windows.Forms.RadioButton rbTwoPlayer;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TrackBar speedSlider;
        private System.Windows.Forms.Button btnChangeColour1;
        private System.Windows.Forms.Button btnChangeColour2;
        private System.Windows.Forms.Button btnHeadColour1;
        private System.Windows.Forms.Button btnHeadColour2;
    }
}