namespace PayRoll_Management_System
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            panel1 = new Panel();
            label5 = new Label();
            label4 = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            UnameTb = new TextBox();
            label3 = new Label();
            UPasswordTb = new TextBox();
            LoginBtn = new Button();
            pictureBox2 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 0, 64);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(300, 689);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.FromArgb(0, 0, 64);
            label5.Font = new Font("Sitka Small Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(76, 324);
            label5.Name = "label5";
            label5.Size = new Size(118, 35);
            label5.TabIndex = 3;
            label5.Text = "Security";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.FromArgb(0, 0, 64);
            label4.Font = new Font("Sitka Small Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(32, 239);
            label4.Name = "label4";
            label4.Size = new Size(245, 35);
            label4.TabIndex = 3;
            label4.Text = "Salary Calculation";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Showcard Gothic", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 0, 64);
            label1.Location = new Point(391, 73);
            label1.Name = "label1";
            label1.Size = new Size(553, 40);
            label1.TabIndex = 1;
            label1.Text = "PayRoll Managemnent System";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.main;
            pictureBox1.Location = new Point(647, 165);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(115, 87);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Sitka Small Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(0, 0, 64);
            label2.Location = new Point(445, 292);
            label2.Name = "label2";
            label2.Size = new Size(169, 35);
            label2.TabIndex = 3;
            label2.Text = "User Name :";
            // 
            // UnameTb
            // 
            UnameTb.BackColor = Color.PaleTurquoise;
            UnameTb.Location = new Point(647, 292);
            UnameTb.Name = "UnameTb";
            UnameTb.Size = new Size(325, 31);
            UnameTb.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Sitka Small Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(0, 0, 64);
            label3.Location = new Point(445, 385);
            label3.Name = "label3";
            label3.Size = new Size(153, 35);
            label3.TabIndex = 3;
            label3.Text = "Password :";
            // 
            // UPasswordTb
            // 
            UPasswordTb.BackColor = Color.PaleTurquoise;
            UPasswordTb.Location = new Point(647, 385);
            UPasswordTb.Name = "UPasswordTb";
            UPasswordTb.Size = new Size(325, 31);
            UPasswordTb.TabIndex = 4;
            // 
            // LoginBtn
            // 
            LoginBtn.BackColor = Color.MidnightBlue;
            LoginBtn.Font = new Font("Snap ITC", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LoginBtn.ForeColor = SystemColors.ControlLightLight;
            LoginBtn.Location = new Point(817, 485);
            LoginBtn.Name = "LoginBtn";
            LoginBtn.Size = new Size(155, 62);
            LoginBtn.TabIndex = 12;
            LoginBtn.Text = "Login";
            LoginBtn.UseVisualStyleBackColor = false;
            LoginBtn.Click += LoginBtn_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(1007, 26);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(115, 87);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 13;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1158, 689);
            Controls.Add(pictureBox2);
            Controls.Add(LoginBtn);
            Controls.Add(UPasswordTb);
            Controls.Add(UnameTb);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private PictureBox pictureBox1;
        private Label label2;
        private TextBox UnameTb;
        private Label label3;
        private TextBox UPasswordTb;
        private Label label4;
        private Button LoginBtn;
        private Label label5;
        private PictureBox pictureBox2;
    }
}