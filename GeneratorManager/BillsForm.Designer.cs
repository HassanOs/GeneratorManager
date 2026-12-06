namespace GeneratorManager
{
    partial class BillsForm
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
            lblSubscriber = new Label();
            cmbSubscriber = new ComboBox();
            lblMonth = new Label();
            nudMonth = new NumericUpDown();
            lblYear = new Label();
            nudYear = new NumericUpDown();
            lblPrevious = new Label();
            txtPrevious = new TextBox();
            lblCurrent = new Label();
            txtCurrent = new TextBox();
            lblFeePerAmp = new Label();
            txtFeePerAmp = new TextBox();
            lblPricePerKwh = new Label();
            txtPricePerKwh = new TextBox();
            btnAddBill = new Button();
            btnClear = new Button();
            txtSearch = new TextBox();
            cmbStatus = new ComboBox();
            lblTotals = new Label();
            dgvBills = new DataGridView();
            btnUpdateBill = new Button();
            btnDeleteBill = new Button();
            btnMarkPaid = new Button();
            ((System.ComponentModel.ISupportInitialize)nudMonth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBills).BeginInit();
            SuspendLayout();
            // 
            // lblSubscriber
            // 
            lblSubscriber.AutoSize = true;
            lblSubscriber.Location = new Point(20, 20);
            lblSubscriber.Name = "lblSubscriber";
            lblSubscriber.TabIndex = 0;
            lblSubscriber.Text = "Subscriber";
            // 
            // cmbSubscriber
            // 
            cmbSubscriber.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSubscriber.Location = new Point(20, 40);
            cmbSubscriber.Name = "cmbSubscriber";
            cmbSubscriber.Size = new Size(220, 23);
            cmbSubscriber.TabIndex = 1;
            cmbSubscriber.SelectedIndexChanged += cmbSubscriber_SelectedIndexChanged;
            // 
            // lblMonth
            // 
            lblMonth.AutoSize = true;
            lblMonth.Location = new Point(20, 75);
            lblMonth.Name = "lblMonth";
            lblMonth.TabIndex = 2;
            lblMonth.Text = "Month";
            // 
            // nudMonth
            // 
            nudMonth.Location = new Point(20, 95);
            nudMonth.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            nudMonth.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudMonth.Name = "nudMonth";
            nudMonth.Size = new Size(100, 23);
            nudMonth.TabIndex = 3;
            nudMonth.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Location = new Point(140, 75);
            lblYear.Name = "lblYear";
            lblYear.TabIndex = 4;
            lblYear.Text = "Year";
            // 
            // nudYear
            // 
            nudYear.Location = new Point(140, 95);
            nudYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            nudYear.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
            nudYear.Name = "nudYear";
            nudYear.Size = new Size(100, 23);
            nudYear.TabIndex = 5;
            nudYear.Value = new decimal(new int[] { 2020, 0, 0, 0 });
            // 
            // lblPrevious
            // 
            lblPrevious.AutoSize = true;
            lblPrevious.Location = new Point(20, 130);
            lblPrevious.Name = "lblPrevious";
            lblPrevious.TabIndex = 6;
            lblPrevious.Text = "Previous Reading";
            // 
            // txtPrevious
            // 
            txtPrevious.Location = new Point(20, 150);
            txtPrevious.Name = "txtPrevious";
            txtPrevious.ReadOnly = true;
            txtPrevious.Size = new Size(220, 23);
            txtPrevious.TabIndex = 7;
            // 
            // lblCurrent
            // 
            lblCurrent.AutoSize = true;
            lblCurrent.Location = new Point(20, 185);
            lblCurrent.Name = "lblCurrent";
            lblCurrent.TabIndex = 8;
            lblCurrent.Text = "Current Reading";
            // 
            // txtCurrent
            // 
            txtCurrent.Location = new Point(20, 205);
            txtCurrent.Name = "txtCurrent";
            txtCurrent.Size = new Size(220, 23);
            txtCurrent.TabIndex = 9;
            // 
            // lblFeePerAmp
            // 
            lblFeePerAmp.AutoSize = true;
            lblFeePerAmp.Location = new Point(20, 240);
            lblFeePerAmp.Name = "lblFeePerAmp";
            lblFeePerAmp.TabIndex = 10;
            lblFeePerAmp.Text = "Fee per Amp ($)";
            // 
            // txtFeePerAmp
            // 
            txtFeePerAmp.Location = new Point(20, 260);
            txtFeePerAmp.Name = "txtFeePerAmp";
            txtFeePerAmp.Size = new Size(220, 23);
            txtFeePerAmp.TabIndex = 11;
            // 
            // lblPricePerKwh
            // 
            lblPricePerKwh.AutoSize = true;
            lblPricePerKwh.Location = new Point(20, 295);
            lblPricePerKwh.Name = "lblPricePerKwh";
            lblPricePerKwh.TabIndex = 12;
            lblPricePerKwh.Text = "Price per kWh ($)";
            // 
            // txtPricePerKwh
            // 
            txtPricePerKwh.Location = new Point(20, 315);
            txtPricePerKwh.Name = "txtPricePerKwh";
            txtPricePerKwh.Size = new Size(220, 23);
            txtPricePerKwh.TabIndex = 13;
            // 
            // btnAddBill
            // 
            btnAddBill.Location = new Point(20, 360);
            btnAddBill.Name = "btnAddBill";
            btnAddBill.Size = new Size(105, 35);
            btnAddBill.TabIndex = 14;
            btnAddBill.Text = "Add Bill";
            btnAddBill.UseVisualStyleBackColor = true;
            btnAddBill.Click += btnAddBill_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(135, 360);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(105, 35);
            btnClear.TabIndex = 15;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(260, 20);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search subscriber";
            txtSearch.Size = new Size(300, 23);
            txtSearch.TabIndex = 16;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Location = new Point(570, 20);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(100, 23);
            cmbStatus.TabIndex = 17;
            cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;
            // 
            // lblTotals
            // 
            lblTotals.AutoSize = true;
            lblTotals.Location = new Point(685, 24);
            lblTotals.Name = "lblTotals";
            lblTotals.TabIndex = 18;
            lblTotals.Text = "";
            // 
            // dgvBills
            // 
            dgvBills.AllowUserToAddRows = false;
            dgvBills.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBills.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBills.Location = new Point(260, 60);
            dgvBills.MultiSelect = false;
            dgvBills.Name = "dgvBills";
            dgvBills.ReadOnly = true;
            dgvBills.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBills.Size = new Size(620, 420);
            dgvBills.TabIndex = 19;
            dgvBills.CellClick += dgvBills_CellClick;
            // 
            // btnUpdateBill
            // 
            btnUpdateBill.Location = new Point(20, 405);
            btnUpdateBill.Name = "btnUpdateBill";
            btnUpdateBill.Size = new Size(105, 35);
            btnUpdateBill.TabIndex = 20;
            btnUpdateBill.Text = "Update";
            btnUpdateBill.UseVisualStyleBackColor = true;
            btnUpdateBill.Click += btnUpdateBill_Click;
            // 
            // btnDeleteBill
            // 
            btnDeleteBill.Location = new Point(135, 405);
            btnDeleteBill.Name = "btnDeleteBill";
            btnDeleteBill.Size = new Size(105, 35);
            btnDeleteBill.TabIndex = 21;
            btnDeleteBill.Text = "Delete";
            btnDeleteBill.UseVisualStyleBackColor = true;
            btnDeleteBill.Click += btnDeleteBill_Click;
            // 
            // btnMarkPaid
            // 
            btnMarkPaid.Location = new Point(20, 450);
            btnMarkPaid.Name = "btnMarkPaid";
            btnMarkPaid.Size = new Size(220, 35);
            btnMarkPaid.TabIndex = 22;
            btnMarkPaid.Text = "Mark as Paid";
            btnMarkPaid.UseVisualStyleBackColor = true;
            btnMarkPaid.Click += btnMarkPaid_Click;
            // 
            // BillsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 500);
            Controls.Add(btnMarkPaid);
            Controls.Add(btnDeleteBill);
            Controls.Add(btnUpdateBill);
            Controls.Add(dgvBills);
            Controls.Add(lblTotals);
            Controls.Add(cmbStatus);
            Controls.Add(txtSearch);
            Controls.Add(btnClear);
            Controls.Add(btnAddBill);
            Controls.Add(txtPricePerKwh);
            Controls.Add(lblPricePerKwh);
            Controls.Add(txtFeePerAmp);
            Controls.Add(lblFeePerAmp);
            Controls.Add(txtCurrent);
            Controls.Add(lblCurrent);
            Controls.Add(txtPrevious);
            Controls.Add(lblPrevious);
            Controls.Add(nudYear);
            Controls.Add(lblYear);
            Controls.Add(nudMonth);
            Controls.Add(lblMonth);
            Controls.Add(cmbSubscriber);
            Controls.Add(lblSubscriber);
            Name = "BillsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Bills & Payments";
            Load += BillsForm_Load;
            ((System.ComponentModel.ISupportInitialize)nudMonth).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBills).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSubscriber;
        private ComboBox cmbSubscriber;
        private Label lblMonth;
        private NumericUpDown nudMonth;
        private Label lblYear;
        private NumericUpDown nudYear;
        private Label lblPrevious;
        private TextBox txtPrevious;
        private Label lblCurrent;
        private TextBox txtCurrent;
        private Label lblFeePerAmp;
        private TextBox txtFeePerAmp;
        private Label lblPricePerKwh;
        private TextBox txtPricePerKwh;
        private Button btnAddBill;
        private Button btnClear;
        private TextBox txtSearch;
        private ComboBox cmbStatus;
        private Label lblTotals;
        private DataGridView dgvBills;
        private Button btnUpdateBill;
        private Button btnDeleteBill;
        private Button btnMarkPaid;
    }
}
