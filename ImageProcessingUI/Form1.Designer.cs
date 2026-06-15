namespace ImageProcessingUI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            btnSharpenRapid = new Button();
            btnSharpenSlow = new Button();
            btnDarkenRapid = new Button();
            btnDarkenSlow = new Button();
            btnReset = new Button();
            lblSharpenTitle = new Label();
            lblDarkenTitle = new Label();
            lblTimesTitle = new Label();
            lblSharpenRapidTime = new Label();
            lblSharpenSlowTime = new Label();
            lblDarkenRapidTime = new Label();
            lblDarkenSlowTime = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1420, 677);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // btnSharpenRapid
            // 
            btnSharpenRapid.BackColor = Color.FromArgb(0, 120, 215);
            btnSharpenRapid.FlatStyle = FlatStyle.Flat;
            btnSharpenRapid.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSharpenRapid.ForeColor = Color.White;
            btnSharpenRapid.Location = new Point(1448, 50);
            btnSharpenRapid.Name = "btnSharpenRapid";
            btnSharpenRapid.Size = new Size(140, 45);
            btnSharpenRapid.TabIndex = 1;
            btnSharpenRapid.Text = "⚡ Rapid";
            btnSharpenRapid.UseVisualStyleBackColor = false;
            btnSharpenRapid.Click += btnSharpenRapid_Click;
            // 
            // btnSharpenSlow
            // 
            btnSharpenSlow.BackColor = Color.FromArgb(0, 153, 76);
            btnSharpenSlow.FlatStyle = FlatStyle.Flat;
            btnSharpenSlow.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSharpenSlow.ForeColor = Color.White;
            btnSharpenSlow.Location = new Point(1598, 50);
            btnSharpenSlow.Name = "btnSharpenSlow";
            btnSharpenSlow.Size = new Size(140, 45);
            btnSharpenSlow.TabIndex = 2;
            btnSharpenSlow.Text = "🐢 Slow";
            btnSharpenSlow.UseVisualStyleBackColor = false;
            btnSharpenSlow.Click += btnSharpenSlow_Click;
            // 
            // btnDarkenRapid
            // 
            btnDarkenRapid.BackColor = Color.FromArgb(80, 50, 120);
            btnDarkenRapid.FlatStyle = FlatStyle.Flat;
            btnDarkenRapid.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDarkenRapid.ForeColor = Color.White;
            btnDarkenRapid.Location = new Point(1448, 150);
            btnDarkenRapid.Name = "btnDarkenRapid";
            btnDarkenRapid.Size = new Size(140, 45);
            btnDarkenRapid.TabIndex = 3;
            btnDarkenRapid.Text = "⚡ Rapid";
            btnDarkenRapid.UseVisualStyleBackColor = false;
            btnDarkenRapid.Click += btnDarkenRapid_Click;
            // 
            // btnDarkenSlow
            // 
            btnDarkenSlow.BackColor = Color.FromArgb(100, 70, 140);
            btnDarkenSlow.FlatStyle = FlatStyle.Flat;
            btnDarkenSlow.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDarkenSlow.ForeColor = Color.White;
            btnDarkenSlow.Location = new Point(1598, 150);
            btnDarkenSlow.Name = "btnDarkenSlow";
            btnDarkenSlow.Size = new Size(140, 45);
            btnDarkenSlow.TabIndex = 4;
            btnDarkenSlow.Text = "🐢 Slow";
            btnDarkenSlow.UseVisualStyleBackColor = false;
            btnDarkenSlow.Click += btnDarkenSlow_Click;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.FromArgb(200, 50, 50);
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnReset.ForeColor = Color.White;
            btnReset.Location = new Point(1448, 220);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(290, 40);
            btnReset.TabIndex = 5;
            btnReset.Text = "🔄 Reset";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // lblSharpenTitle
            // 
            lblSharpenTitle.AutoSize = true;
            lblSharpenTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSharpenTitle.ForeColor = Color.FromArgb(100, 180, 255);
            lblSharpenTitle.Location = new Point(1448, 15);
            lblSharpenTitle.Name = "lblSharpenTitle";
            lblSharpenTitle.Size = new Size(162, 25);
            lblSharpenTitle.TabIndex = 10;
            lblSharpenTitle.Text = "🔪 SHARPENING";
            // 
            // lblDarkenTitle
            // 
            lblDarkenTitle.AutoSize = true;
            lblDarkenTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDarkenTitle.ForeColor = Color.FromArgb(200, 130, 255);
            lblDarkenTitle.Location = new Point(1448, 115);
            lblDarkenTitle.Name = "lblDarkenTitle";
            lblDarkenTitle.Size = new Size(150, 25);
            lblDarkenTitle.TabIndex = 11;
            lblDarkenTitle.Text = "🌑 DARKENING";
            // 
            // lblTimesTitle
            // 
            lblTimesTitle.AutoSize = true;
            lblTimesTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTimesTitle.ForeColor = Color.FromArgb(255, 200, 50);
            lblTimesTitle.Location = new Point(1448, 290);
            lblTimesTitle.Name = "lblTimesTitle";
            lblTimesTitle.Size = new Size(181, 28);
            lblTimesTitle.TabIndex = 20;
            lblTimesTitle.Text = "⏱️ TIME RESULTS";
            // 
            // lblSharpenRapidTime
            // 
            lblSharpenRapidTime.Font = new Font("Consolas", 11F, FontStyle.Bold);
            lblSharpenRapidTime.ForeColor = Color.FromArgb(80, 200, 255);
            lblSharpenRapidTime.Location = new Point(1448, 330);
            lblSharpenRapidTime.Name = "lblSharpenRapidTime";
            lblSharpenRapidTime.Size = new Size(290, 60);
            lblSharpenRapidTime.TabIndex = 21;
            lblSharpenRapidTime.Text = "⚡ Sharpen Rapid:\n   --- ms";
            // 
            // lblSharpenSlowTime
            // 
            lblSharpenSlowTime.Font = new Font("Consolas", 11F, FontStyle.Bold);
            lblSharpenSlowTime.ForeColor = Color.FromArgb(80, 255, 130);
            lblSharpenSlowTime.Location = new Point(1448, 400);
            lblSharpenSlowTime.Name = "lblSharpenSlowTime";
            lblSharpenSlowTime.Size = new Size(290, 60);
            lblSharpenSlowTime.TabIndex = 22;
            lblSharpenSlowTime.Text = "🐢 Sharpen Slow:\n   --- ms";
            // 
            // lblDarkenRapidTime
            // 
            lblDarkenRapidTime.Font = new Font("Consolas", 11F, FontStyle.Bold);
            lblDarkenRapidTime.ForeColor = Color.FromArgb(200, 150, 255);
            lblDarkenRapidTime.Location = new Point(1448, 470);
            lblDarkenRapidTime.Name = "lblDarkenRapidTime";
            lblDarkenRapidTime.Size = new Size(290, 60);
            lblDarkenRapidTime.TabIndex = 23;
            lblDarkenRapidTime.Text = "⚡ Darken Rapid:\n   --- ms";
            // 
            // lblDarkenSlowTime
            // 
            lblDarkenSlowTime.Font = new Font("Consolas", 11F, FontStyle.Bold);
            lblDarkenSlowTime.ForeColor = Color.FromArgb(255, 150, 180);
            lblDarkenSlowTime.Location = new Point(1448, 540);
            lblDarkenSlowTime.Name = "lblDarkenSlowTime";
            lblDarkenSlowTime.Size = new Size(290, 60);
            lblDarkenSlowTime.TabIndex = 24;
            lblDarkenSlowTime.Text = "🐢 Darken Slow:\n   --- ms";
            // 
            // button1
            // 
            button1.Location = new Point(1532, 632);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 25;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(25, 25, 30);
            ClientSize = new Size(1755, 700);
            Controls.Add(button1);
            Controls.Add(lblSharpenTitle);
            Controls.Add(btnSharpenRapid);
            Controls.Add(btnSharpenSlow);
            Controls.Add(lblDarkenTitle);
            Controls.Add(btnDarkenRapid);
            Controls.Add(btnDarkenSlow);
            Controls.Add(btnReset);
            Controls.Add(lblTimesTitle);
            Controls.Add(lblSharpenRapidTime);
            Controls.Add(lblSharpenSlowTime);
            Controls.Add(lblDarkenRapidTime);
            Controls.Add(lblDarkenSlowTime);
            Controls.Add(pictureBox1);
            ForeColor = Color.White;
            Name = "Form1";
            Text = "Image Processing - Time Comparison";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Button btnSharpenRapid;
        private Button btnSharpenSlow;
        private Button btnDarkenRapid;
        private Button btnDarkenSlow;
        private Button btnReset;
        private Label lblSharpenTitle;
        private Label lblDarkenTitle;
        private Label lblTimesTitle;
        private Label lblSharpenRapidTime;
        private Label lblSharpenSlowTime;
        private Label lblDarkenRapidTime;
        private Label lblDarkenSlowTime;
        private Button button1;
    }
}
