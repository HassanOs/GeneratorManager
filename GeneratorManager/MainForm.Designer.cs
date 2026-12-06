namespace GeneratorManager
{
    partial class MainForm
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
            lblWelcome = new Label();
            btnSubscribers = new Button();
            btnBills = new Button();
            btnLogout = new Button();
            lblTotalSubscribers = new Label();
            lblUnpaidBills = new Label();
            lblMonthKwh = new Label();
            lblMonthBilled = new Label();
            lblMonthCollected = new Label();
            lblUnpaidTitle = new Label();
            dgvUnpaid = new DataGridView();
            picLogo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dgvUnpaid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(30, 42, 56);
            lblWelcome.Location = new Point(0, 25);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(760, 35);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnSubscribers
            // 
            btnSubscribers.Location = new Point(30, 85);
            btnSubscribers.Name = "btnSubscribers";
            btnSubscribers.Size = new Size(260, 40);
            btnSubscribers.TabIndex = 1;
            btnSubscribers.Text = "Subscribers";
            btnSubscribers.UseVisualStyleBackColor = true;
            btnSubscribers.Click += btnSubscribers_Click;
            // 
            // btnBills
            // 
            btnBills.Location = new Point(30, 140);
            btnBills.Name = "btnBills";
            btnBills.Size = new Size(260, 40);
            btnBills.TabIndex = 2;
            btnBills.Text = "Bills && Payments";
            btnBills.UseVisualStyleBackColor = true;
            btnBills.Click += btnBills_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(30, 195);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(260, 35);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblTotalSubscribers
            // 
            lblTotalSubscribers.AutoSize = true;
            lblTotalSubscribers.Font = new Font("Segoe UI", 11F);
            lblTotalSubscribers.Location = new Point(330, 85);
            lblTotalSubscribers.Name = "lblTotalSubscribers";
            lblTotalSubscribers.TabIndex = 4;
            lblTotalSubscribers.Text = "lblTotalSubscribers";
            // 
            // lblUnpaidBills
            // 
            lblUnpaidBills.AutoSize = true;
            lblUnpaidBills.Font = new Font("Segoe UI", 11F);
            lblUnpaidBills.Location = new Point(330, 110);
            lblUnpaidBills.Name = "lblUnpaidBills";
            lblUnpaidBills.TabIndex = 5;
            lblUnpaidBills.Text = "lblUnpaidBills";
            // 
            // lblMonthKwh
            // 
            lblMonthKwh.AutoSize = true;
            lblMonthKwh.Font = new Font("Segoe UI", 11F);
            lblMonthKwh.Location = new Point(330, 135);
            lblMonthKwh.Name = "lblMonthKwh";
            lblMonthKwh.TabIndex = 6;
            lblMonthKwh.Text = "lblMonthKwh";
            // 
            // lblMonthBilled
            // 
            lblMonthBilled.AutoSize = true;
            lblMonthBilled.Font = new Font("Segoe UI", 11F);
            lblMonthBilled.Location = new Point(330, 160);
            lblMonthBilled.Name = "lblMonthBilled";
            lblMonthBilled.TabIndex = 7;
            lblMonthBilled.Text = "lblMonthBilled";
            // 
            // lblMonthCollected
            // 
            lblMonthCollected.AutoSize = true;
            lblMonthCollected.Font = new Font("Segoe UI", 11F);
            lblMonthCollected.Location = new Point(330, 185);
            lblMonthCollected.Name = "lblMonthCollected";
            lblMonthCollected.TabIndex = 8;
            lblMonthCollected.Text = "lblMonthCollected";
            // 
            // lblUnpaidTitle
            // 
            lblUnpaidTitle.AutoSize = true;
            lblUnpaidTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblUnpaidTitle.ForeColor = Color.FromArgb(30, 42, 56);
            lblUnpaidTitle.Location = new Point(30, 255);
            lblUnpaidTitle.Name = "lblUnpaidTitle";
            lblUnpaidTitle.TabIndex = 9;
            lblUnpaidTitle.Text = "Subscribers who haven't paid";
            // 
            // dgvUnpaid
            // 
            dgvUnpaid.AllowUserToAddRows = false;
            dgvUnpaid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUnpaid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUnpaid.Location = new Point(30, 285);
            dgvUnpaid.Name = "dgvUnpaid";
            dgvUnpaid.ReadOnly = true;
            dgvUnpaid.Size = new Size(700, 120);
            dgvUnpaid.TabIndex = 10;
            // 
            // picLogo
            // 
            picLogo.Location = new Point(30, 18);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(45, 45);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 11;
            picLogo.TabStop = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 425);
            Controls.Add(picLogo);
            Controls.Add(dgvUnpaid);
            Controls.Add(lblUnpaidTitle);
            Controls.Add(lblMonthCollected);
            Controls.Add(lblMonthBilled);
            Controls.Add(lblMonthKwh);
            Controls.Add(lblUnpaidBills);
            Controls.Add(lblTotalSubscribers);
            Controls.Add(btnLogout);
            Controls.Add(btnBills);
            Controls.Add(btnSubscribers);
            Controls.Add(lblWelcome);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUnpaid).EndInit();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private Button btnSubscribers;
        private Button btnBills;
        private Button btnLogout;
        private Label lblTotalSubscribers;
        private Label lblUnpaidBills;
        private Label lblMonthKwh;
        private Label lblMonthBilled;
        private Label lblMonthCollected;
        private Label lblUnpaidTitle;
        private DataGridView dgvUnpaid;
        private PictureBox picLogo;
    }
}
