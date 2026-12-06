namespace GeneratorManager
{
    partial class SubscribersForm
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
            lblName = new Label();
            txtName = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblAmperes = new Label();
            cmbAmperes = new ComboBox();
            lblStartDate = new Label();
            dtpStartDate = new DateTimePicker();
            btnAdd = new Button();
            btnClear = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            txtSearch = new TextBox();
            cmbFilterAmp = new ComboBox();
            lblResultCount = new Label();
            dgvSubscribers = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvSubscribers).BeginInit();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 20);
            lblName.Name = "lblName";
            lblName.Size = new Size(61, 15);
            lblName.TabIndex = 0;
            lblName.Text = "Full Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(20, 40);
            txtName.Name = "txtName";
            txtName.Size = new Size(220, 23);
            txtName.TabIndex = 1;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(20, 75);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(49, 15);
            lblAddress.TabIndex = 2;
            lblAddress.Text = "Address";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(20, 95);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(220, 23);
            txtAddress.TabIndex = 3;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(20, 130);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(41, 15);
            lblPhone.TabIndex = 4;
            lblPhone.Text = "Phone";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(20, 150);
            txtPhone.MaxLength = 8;
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(220, 23);
            txtPhone.TabIndex = 5;
            // 
            // lblAmperes
            // 
            lblAmperes.AutoSize = true;
            lblAmperes.Location = new Point(20, 185);
            lblAmperes.Name = "lblAmperes";
            lblAmperes.Size = new Size(53, 15);
            lblAmperes.TabIndex = 6;
            lblAmperes.Text = "Amperes";
            // 
            // cmbAmperes
            // 
            cmbAmperes.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAmperes.Location = new Point(20, 205);
            cmbAmperes.Name = "cmbAmperes";
            cmbAmperes.Size = new Size(220, 23);
            cmbAmperes.TabIndex = 7;
            // 
            // lblStartDate
            // 
            lblStartDate.AutoSize = true;
            lblStartDate.Location = new Point(20, 240);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(58, 15);
            lblStartDate.TabIndex = 8;
            lblStartDate.Text = "Start Date";
            // 
            // dtpStartDate
            // 
            dtpStartDate.Format = DateTimePickerFormat.Short;
            dtpStartDate.Location = new Point(20, 260);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(220, 23);
            dtpStartDate.TabIndex = 9;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(20, 305);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(105, 35);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(135, 305);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(105, 35);
            btnClear.TabIndex = 11;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(20, 350);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(105, 35);
            btnUpdate.TabIndex = 13;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(135, 350);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(105, 35);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(260, 20);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search name, phone or address";
            txtSearch.Size = new Size(300, 23);
            txtSearch.TabIndex = 15;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // cmbFilterAmp
            // 
            cmbFilterAmp.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterAmp.Location = new Point(570, 20);
            cmbFilterAmp.Name = "cmbFilterAmp";
            cmbFilterAmp.Size = new Size(100, 23);
            cmbFilterAmp.TabIndex = 16;
            cmbFilterAmp.SelectedIndexChanged += cmbFilterAmp_SelectedIndexChanged;
            // 
            // lblResultCount
            // 
            lblResultCount.AutoSize = true;
            lblResultCount.Location = new Point(685, 24);
            lblResultCount.Name = "lblResultCount";
            lblResultCount.Size = new Size(0, 15);
            lblResultCount.TabIndex = 17;
            // 
            // dgvSubscribers
            // 
            dgvSubscribers.AllowUserToAddRows = false;
            dgvSubscribers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSubscribers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSubscribers.Location = new Point(260, 60);
            dgvSubscribers.MultiSelect = false;
            dgvSubscribers.Name = "dgvSubscribers";
            dgvSubscribers.ReadOnly = true;
            dgvSubscribers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSubscribers.Size = new Size(620, 380);
            dgvSubscribers.TabIndex = 12;
            dgvSubscribers.CellClick += dgvSubscribers_CellClick;
            // 
            // SubscribersForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 460);
            Controls.Add(lblResultCount);
            Controls.Add(cmbFilterAmp);
            Controls.Add(txtSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(dgvSubscribers);
            Controls.Add(btnClear);
            Controls.Add(btnAdd);
            Controls.Add(dtpStartDate);
            Controls.Add(lblStartDate);
            Controls.Add(cmbAmperes);
            Controls.Add(lblAmperes);
            Controls.Add(txtPhone);
            Controls.Add(lblPhone);
            Controls.Add(txtAddress);
            Controls.Add(lblAddress);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Name = "SubscribersForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Subscribers";
            Load += SubscribersForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSubscribers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox txtName;
        private Label lblAddress;
        private TextBox txtAddress;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblAmperes;
        private ComboBox cmbAmperes;
        private Label lblStartDate;
        private DateTimePicker dtpStartDate;
        private Button btnAdd;
        private Button btnClear;
        private DataGridView dgvSubscribers;
        private Button btnUpdate;
        private Button btnDelete;
        private TextBox txtSearch;
        private ComboBox cmbFilterAmp;
        private Label lblResultCount;
    }
}
