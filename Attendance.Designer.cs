namespace PayRoll_Management_System
{
    partial class Attendance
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Attendance));
            panel3 = new Panel();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            SaveBtn = new Button();
            panel1 = new Panel();
            DeleteBtn = new Button();
            EditBtn = new Button();
            AttendanceDGV = new DataGridView();
            label15 = new Label();
            label14 = new Label();
            label13 = new Label();
            label10 = new Label();
            label8 = new Label();
            label2 = new Label();
            AttDate = new DateTimePicker();
            EmpIdCb = new ComboBox();
            ExcusedTb = new TextBox();
            PresenceTb = new TextBox();
            AbsTb = new TextBox();
            EmpNameTb = new TextBox();
            panel2 = new Panel();
            panel4 = new Panel();
            pictureBox9 = new PictureBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            pictureBox8 = new PictureBox();
            label1 = new Label();
            pictureBox6 = new PictureBox();
            pictureBox1 = new PictureBox();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            pictureBox2 = new PictureBox();
            pictureBox7 = new PictureBox();
            pictureBox5 = new PictureBox();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)AttendanceDGV).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            SuspendLayout();
            // 
            // panel3
            // 
            panel3.BackColor = Color.DarkSlateGray;
            panel3.Controls.Add(pictureBox4);
            panel3.Location = new Point(32, 451);
            panel3.Name = "panel3";
            panel3.Size = new Size(195, 98);
            panel3.TabIndex = 19;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.attendance;
            pictureBox4.Location = new Point(3, 8);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(115, 87);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 15;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.payment_job;
            pictureBox3.Location = new Point(32, 311);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(115, 87);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 7;
            pictureBox3.TabStop = false;
            // 
            // SaveBtn
            // 
            SaveBtn.BackColor = Color.MidnightBlue;
            SaveBtn.Font = new Font("Snap ITC", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SaveBtn.ForeColor = SystemColors.ControlLightLight;
            SaveBtn.Location = new Point(1153, 399);
            SaveBtn.Name = "SaveBtn";
            SaveBtn.Size = new Size(155, 62);
            SaveBtn.TabIndex = 11;
            SaveBtn.Text = "Save";
            SaveBtn.UseVisualStyleBackColor = false;
            SaveBtn.Click += SaveBtn_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightCyan;
            panel1.Controls.Add(SaveBtn);
            panel1.Controls.Add(DeleteBtn);
            panel1.Controls.Add(EditBtn);
            panel1.Controls.Add(AttendanceDGV);
            panel1.Controls.Add(label15);
            panel1.Controls.Add(label14);
            panel1.Controls.Add(label13);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(AttDate);
            panel1.Controls.Add(EmpIdCb);
            panel1.Controls.Add(ExcusedTb);
            panel1.Controls.Add(PresenceTb);
            panel1.Controls.Add(AbsTb);
            panel1.Controls.Add(EmpNameTb);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(214, -1);
            panel1.Name = "panel1";
            panel1.Size = new Size(1685, 1143);
            panel1.TabIndex = 12;
            // 
            // DeleteBtn
            // 
            DeleteBtn.BackColor = Color.OrangeRed;
            DeleteBtn.Font = new Font("Snap ITC", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DeleteBtn.ForeColor = SystemColors.ControlLightLight;
            DeleteBtn.Location = new Point(777, 399);
            DeleteBtn.Name = "DeleteBtn";
            DeleteBtn.Size = new Size(155, 62);
            DeleteBtn.TabIndex = 11;
            DeleteBtn.Text = "Delete";
            DeleteBtn.UseVisualStyleBackColor = false;
            // 
            // EditBtn
            // 
            EditBtn.BackColor = Color.ForestGreen;
            EditBtn.Font = new Font("Snap ITC", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            EditBtn.ForeColor = SystemColors.ControlLightLight;
            EditBtn.Location = new Point(384, 399);
            EditBtn.Name = "EditBtn";
            EditBtn.Size = new Size(155, 62);
            EditBtn.TabIndex = 11;
            EditBtn.Text = "Edit";
            EditBtn.UseVisualStyleBackColor = false;
            EditBtn.Click += EditBtn_Click;
            // 
            // AttendanceDGV
            // 
            AttendanceDGV.BackgroundColor = SystemColors.ControlLightLight;
            AttendanceDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            AttendanceDGV.Location = new Point(42, 540);
            AttendanceDGV.Name = "AttendanceDGV";
            AttendanceDGV.RowHeadersWidth = 62;
            AttendanceDGV.Size = new Size(1587, 500);
            AttendanceDGV.TabIndex = 10;
            AttendanceDGV.CellContentClick += AttendanceDGV_CellContentClick;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Book Antiqua", 14F, FontStyle.Bold);
            label15.ForeColor = Color.MidnightBlue;
            label15.Location = new Point(960, 161);
            label15.Name = "label15";
            label15.Size = new Size(98, 32);
            label15.TabIndex = 9;
            label15.Text = "Period";
            label15.Click += label15_Click;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Book Antiqua", 14F, FontStyle.Bold);
            label14.ForeColor = Color.MidnightBlue;
            label14.Location = new Point(960, 253);
            label14.Name = "label14";
            label14.Size = new Size(117, 32);
            label14.TabIndex = 9;
            label14.Text = "Excused";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Book Antiqua", 14F, FontStyle.Bold);
            label13.ForeColor = Color.MidnightBlue;
            label13.Location = new Point(131, 262);
            label13.Name = "label13";
            label13.Size = new Size(108, 32);
            label13.TabIndex = 9;
            label13.Text = "Present";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Book Antiqua", 14F, FontStyle.Bold);
            label10.ForeColor = Color.MidnightBlue;
            label10.Location = new Point(531, 253);
            label10.Name = "label10";
            label10.Size = new Size(105, 32);
            label10.TabIndex = 9;
            label10.Text = "Absent";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Book Antiqua", 14F, FontStyle.Bold);
            label8.ForeColor = Color.MidnightBlue;
            label8.Location = new Point(131, 172);
            label8.Name = "label8";
            label8.Size = new Size(183, 32);
            label8.TabIndex = 9;
            label8.Text = "Employee ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Book Antiqua", 14F, FontStyle.Bold);
            label2.ForeColor = Color.MidnightBlue;
            label2.Location = new Point(531, 161);
            label2.Name = "label2";
            label2.Size = new Size(90, 32);
            label2.TabIndex = 9;
            label2.Text = "Name";
            // 
            // AttDate
            // 
            AttDate.Location = new Point(972, 204);
            AttDate.Name = "AttDate";
            AttDate.Size = new Size(300, 31);
            AttDate.TabIndex = 7;
            // 
            // EmpIdCb
            // 
            EmpIdCb.FormattingEnabled = true;
            EmpIdCb.Items.AddRange(new object[] { "Male", "Female" });
            EmpIdCb.Location = new Point(140, 215);
            EmpIdCb.Name = "EmpIdCb";
            EmpIdCb.Size = new Size(300, 33);
            EmpIdCb.TabIndex = 4;
            EmpIdCb.SelectionChangeCommitted += EmpIdCb_SelectionChangeCommitted;
            // 
            // ExcusedTb
            // 
            ExcusedTb.Location = new Point(979, 296);
            ExcusedTb.Name = "ExcusedTb";
            ExcusedTb.Size = new Size(333, 31);
            ExcusedTb.TabIndex = 3;
            // 
            // PresenceTb
            // 
            PresenceTb.Location = new Point(140, 297);
            PresenceTb.Name = "PresenceTb";
            PresenceTb.Size = new Size(266, 31);
            PresenceTb.TabIndex = 3;
            // 
            // AbsTb
            // 
            AbsTb.Location = new Point(544, 296);
            AbsTb.Name = "AbsTb";
            AbsTb.Size = new Size(271, 31);
            AbsTb.TabIndex = 2;
            // 
            // EmpNameTb
            // 
            EmpNameTb.Enabled = false;
            EmpNameTb.Location = new Point(540, 204);
            EmpNameTb.Name = "EmpNameTb";
            EmpNameTb.Size = new Size(300, 31);
            EmpNameTb.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightSeaGreen;
            panel2.Controls.Add(panel4);
            panel2.Controls.Add(pictureBox9);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(pictureBox8);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(0, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(1685, 125);
            panel2.TabIndex = 0;
            // 
            // panel4
            // 
            panel4.BackColor = Color.MidnightBlue;
            panel4.Location = new Point(828, 88);
            panel4.Name = "panel4";
            panel4.Size = new Size(217, 10);
            panel4.TabIndex = 12;
            // 
            // pictureBox9
            // 
            pictureBox9.Image = Properties.Resources.logout;
            pictureBox9.Location = new Point(1468, 883);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(115, 107);
            pictureBox9.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox9.TabIndex = 1;
            pictureBox9.TabStop = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Showcard Gothic", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ControlLightLight;
            label7.Location = new Point(1103, 43);
            label7.Name = "label7";
            label7.Size = new Size(239, 40);
            label7.TabIndex = 0;
            label7.Text = "ISSUE SALARY";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Showcard Gothic", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ControlLightLight;
            label6.Location = new Point(828, 43);
            label6.Name = "label6";
            label6.Size = new Size(227, 40);
            label6.TabIndex = 0;
            label6.Text = "ATTENDANCE";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Showcard Gothic", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ControlLightLight;
            label5.Location = new Point(613, 43);
            label5.Name = "label5";
            label5.Size = new Size(166, 40);
            label5.TabIndex = 0;
            label5.Text = "ADVANCE";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Showcard Gothic", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlLightLight;
            label4.Location = new Point(448, 43);
            label4.Name = "label4";
            label4.Size = new Size(126, 40);
            label4.TabIndex = 0;
            label4.Text = "BONUS";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Showcard Gothic", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(207, 43);
            label3.Name = "label3";
            label3.Size = new Size(189, 40);
            label3.TabIndex = 0;
            label3.Text = "EMPLOYEE";
            // 
            // pictureBox8
            // 
            pictureBox8.Image = (Image)resources.GetObject("pictureBox8.Image");
            pictureBox8.Location = new Point(1468, 11);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(115, 87);
            pictureBox8.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox8.TabIndex = 1;
            pictureBox8.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Showcard Gothic", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(42, 43);
            label1.Name = "label1";
            label1.Size = new Size(114, 40);
            label1.TabIndex = 0;
            label1.Text = "HOME";
            // 
            // pictureBox6
            // 
            pictureBox6.Image = Properties.Resources.Pay_chequce;
            pictureBox6.Location = new Point(32, 708);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(115, 87);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 18;
            pictureBox6.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.main;
            pictureBox1.Location = new Point(32, 33);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(115, 87);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 17;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.home;
            pictureBox2.Location = new Point(32, 190);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(115, 87);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 16;
            pictureBox2.TabStop = false;
            // 
            // pictureBox7
            // 
            pictureBox7.Image = Properties.Resources.logout;
            pictureBox7.Location = new Point(32, 905);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(115, 107);
            pictureBox7.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox7.TabIndex = 13;
            pictureBox7.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = Properties.Resources.loyalty_card;
            pictureBox5.Location = new Point(32, 577);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(115, 87);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 14;
            pictureBox5.TabStop = false;
            // 
            // Attendance
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1902, 994);
            Controls.Add(panel3);
            Controls.Add(pictureBox3);
            Controls.Add(panel1);
            Controls.Add(pictureBox6);
            Controls.Add(pictureBox1);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox7);
            Controls.Add(pictureBox5);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Attendance";
            Text = "Attendance";
            Load += Attendance_Load;
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)AttendanceDGV).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private Button SaveBtn;
        private Panel panel1;
        private Button DeleteBtn;
        private Button EditBtn;
        private DataGridView AttendanceDGV;
        private Label label15;
        private Label label14;
        private Label label13;
        private Label label10;
        private Label label8;
        private Label label2;
        private DateTimePicker AttDate;
        private ComboBox EmpIdCb;
        private TextBox ExcusedTb;
        private TextBox PresenceTb;
        private TextBox AbsTb;
        private TextBox EmpNameTb;
        private Panel panel2;
        private Panel panel4;
        private PictureBox pictureBox9;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private PictureBox pictureBox8;
        private Label label1;
        private PictureBox pictureBox6;
        private PictureBox pictureBox1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox7;
        private PictureBox pictureBox5;
    }
}