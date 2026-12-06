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
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblWelcome.Location = new Point(0, 25);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(434, 35);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnSubscribers
            // 
            btnSubscribers.Location = new Point(87, 85);
            btnSubscribers.Name = "btnSubscribers";
            btnSubscribers.Size = new Size(260, 40);
            btnSubscribers.TabIndex = 1;
            btnSubscribers.Text = "Subscribers";
            btnSubscribers.UseVisualStyleBackColor = true;
            btnSubscribers.Click += btnSubscribers_Click;
            // 
            // btnBills
            // 
            btnBills.Location = new Point(87, 140);
            btnBills.Name = "btnBills";
            btnBills.Size = new Size(260, 40);
            btnBills.TabIndex = 2;
            btnBills.Text = "Bills && Payments";
            btnBills.UseVisualStyleBackColor = true;
            btnBills.Click += btnBills_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(87, 210);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(260, 35);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(434, 281);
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
            ResumeLayout(false);
        }

        #endregion

        private Label lblWelcome;
        private Button btnSubscribers;
        private Button btnBills;
        private Button btnLogout;
    }
}
