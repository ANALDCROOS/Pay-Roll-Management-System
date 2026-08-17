namespace PayRoll_Management_System
{
    partial class Bonus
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Bonus));
            BonusDGV = new DataGridView();
            panel4 = new Panel();
            SaveBtn = new Button();
            DeleteBtn = new Button();
            EditBtn = new Button();
            label13 = new Label();
            label2 = new Label();
            BAmountTb = new TextBox();
            BNameTb = new TextBox();
            label4 = new Label();
            pictureBox8 = new PictureBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)BonusDGV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // BonusDGV
            // 
            BonusDGV.BackgroundColor = SystemColors.ControlLightLight;
            BonusDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            BonusDGV.Location = new Point(58, 339);
            BonusDGV.Name = "BonusDGV";
            BonusDGV.RowHeadersWidth = 62;
            BonusDGV.Size = new Size(1310, 376);
            BonusDGV.TabIndex = 49;
            BonusDGV.CellContentClick += BonusDGV_CellContentClick;
            // 
            // panel4
            // 
            panel4.BackColor = Color.MidnightBlue;
            panel4.Location = new Point(587, 107);
            panel4.Name = "panel4";
            panel4.Size = new Size(128, 10);
            panel4.TabIndex = 53;
            // 
            // SaveBtn
            // 
            SaveBtn.BackColor = Color.MidnightBlue;
            SaveBtn.Font = new Font("Snap ITC", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SaveBtn.ForeColor = SystemColors.ControlLightLight;
            SaveBtn.Location = new Point(940, 260);
            SaveBtn.Name = "SaveBtn";
            SaveBtn.Size = new Size(155, 58);
            SaveBtn.TabIndex = 50;
            SaveBtn.Text = "Save";
            SaveBtn.UseVisualStyleBackColor = false;
            SaveBtn.Click += SaveBtn_Click;
            // 
            // DeleteBtn
            // 
            DeleteBtn.BackColor = Color.OrangeRed;
            DeleteBtn.Font = new Font("Snap ITC", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DeleteBtn.ForeColor = SystemColors.ControlLightLight;
            DeleteBtn.Location = new Point(607, 260);
            DeleteBtn.Name = "DeleteBtn";
            DeleteBtn.Size = new Size(155, 58);
            DeleteBtn.TabIndex = 51;
            DeleteBtn.Text = "Delete";
            DeleteBtn.UseVisualStyleBackColor = false;
            DeleteBtn.Click += DeleteBtn_Click;
            // 
            // EditBtn
            // 
            EditBtn.BackColor = Color.ForestGreen;
            EditBtn.Font = new Font("Snap ITC", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            EditBtn.ForeColor = SystemColors.ControlLightLight;
            EditBtn.Location = new Point(283, 260);
            EditBtn.Name = "EditBtn";
            EditBtn.Size = new Size(155, 58);
            EditBtn.TabIndex = 52;
            EditBtn.Text = "Edit";
            EditBtn.UseVisualStyleBackColor = false;
            EditBtn.Click += EditBtn_Click;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Book Antiqua", 14F, FontStyle.Bold);
            label13.ForeColor = Color.MidnightBlue;
            label13.Location = new Point(810, 144);
            label13.Name = "label13";
            label13.Size = new Size(120, 32);
            label13.TabIndex = 47;
            label13.Text = "Amount";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Book Antiqua", 14F, FontStyle.Bold);
            label2.ForeColor = Color.MidnightBlue;
            label2.Location = new Point(274, 144);
            label2.Name = "label2";
            label2.Size = new Size(90, 32);
            label2.TabIndex = 48;
            label2.Text = "Name";
            // 
            // BAmountTb
            // 
            BAmountTb.Location = new Point(829, 187);
            BAmountTb.Name = "BAmountTb";
            BAmountTb.Size = new Size(266, 31);
            BAmountTb.TabIndex = 46;
            // 
            // BNameTb
            // 
            BNameTb.Location = new Point(283, 187);
            BNameTb.Name = "BNameTb";
            BNameTb.Size = new Size(300, 31);
            BNameTb.TabIndex = 45;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.MidnightBlue;
            label4.Font = new Font("Showcard Gothic", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Gold;
            label4.Location = new Point(587, 45);
            label4.Name = "label4";
            label4.Size = new Size(126, 40);
            label4.TabIndex = 44;
            label4.Text = "BONUS";
            // 
            // pictureBox8
            // 
            pictureBox8.Image = (Image)resources.GetObject("pictureBox8.Image");
            pictureBox8.Location = new Point(1221, 30);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(115, 87);
            pictureBox8.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox8.TabIndex = 43;
            pictureBox8.TabStop = false;
            pictureBox8.Click += pictureBox8_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.main;
            pictureBox1.Location = new Point(49, 45);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(115, 87);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 42;
            pictureBox1.TabStop = false;
            // 
            // Bonus
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1413, 725);
            Controls.Add(BonusDGV);
            Controls.Add(panel4);
            Controls.Add(SaveBtn);
            Controls.Add(DeleteBtn);
            Controls.Add(EditBtn);
            Controls.Add(label13);
            Controls.Add(label2);
            Controls.Add(BAmountTb);
            Controls.Add(BNameTb);
            Controls.Add(label4);
            Controls.Add(pictureBox8);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Bonus";
            Text = "Bonus";
            Load += Bonus_Load;
            ((System.ComponentModel.ISupportInitialize)BonusDGV).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView BonusDGV;
        private Panel panel4;
        private Button SaveBtn;
        private Button DeleteBtn;
        private Button EditBtn;
        private Label label13;
        private Label label2;
        private TextBox BAmountTb;
        private TextBox BNameTb;
        private Label label4;
        private PictureBox pictureBox8;
        private PictureBox pictureBox1;
    }
}