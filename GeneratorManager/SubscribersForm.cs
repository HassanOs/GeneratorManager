using GeneratorManager.Data;
using GeneratorManager.Models;

namespace GeneratorManager
{
    public partial class SubscribersForm : Form
    {
        private int selectedId = -1;

        public SubscribersForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            Theme.AddHeader(this, "Subscribers");
        }

        private void SubscribersForm_Load(object sender, EventArgs e)
        {
            cmbAmperes.Items.AddRange(new object[] { 5, 10, 15, 20, 25, 30 });
            cmbAmperes.SelectedIndex = 0;

            cmbFilterAmp.Items.AddRange(new object[] { "All", "5", "10", "15", "20", "25", "30" });
            cmbFilterAmp.SelectedIndex = 0;

            RefreshGrid();
        }

        private void RefreshGrid()
        {
            string key = txtSearch.Text.Trim().ToLower();
            string amp = cmbFilterAmp.SelectedItem?.ToString() ?? "All";

            var result = DataStore.Subscribers
                .Where(s => s.FullName.ToLower().Contains(key)
                         || s.Phone.Contains(key)
                         || s.Address.ToLower().Contains(key))
                .Where(s => amp == "All" || s.Amperes.ToString() == amp)
                .OrderBy(s => s.FullName)
                .ToList();

            dgvSubscribers.DataSource = null;
            dgvSubscribers.DataSource = result;
            lblResultCount.Text = $"{result.Count} subscriber(s)";

            dgvSubscribers.Columns["FullName"].HeaderText = "Full Name";
            dgvSubscribers.Columns["StartDate"].HeaderText = "Start Date";
            dgvSubscribers.Columns["Amperes"].HeaderText = "Amps";
            dgvSubscribers.Columns["Id"].FillWeight = 40;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void cmbFilterAmp_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Missing data",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (txtPhone.Text.Length != 8 || !txtPhone.Text.All(char.IsDigit))
            {
                MessageBox.Show("Phone number must be exactly 8 digits.", "Invalid phone",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearInputs()
        {
            selectedId = -1;
            txtName.Clear();
            txtAddress.Clear();
            txtPhone.Clear();
            cmbAmperes.SelectedIndex = 0;
            dtpStartDate.Value = DateTime.Today;
            dgvSubscribers.ClearSelection();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            string phone = txtPhone.Text.Trim();

            if (DataStore.Subscribers.Any(s => s.Phone == phone))
            {
                MessageBox.Show("A subscriber with this phone number already exists.", "Duplicate",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Subscriber sub = new Subscriber
            {
                Id = DataStore.NextSubscriberId(),
                FullName = txtName.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                Phone = phone,
                Amperes = (int)cmbAmperes.SelectedItem!,
                StartDate = dtpStartDate.Value.Date
            };

            DataStore.Subscribers.Add(sub);
            RefreshGrid();
            ClearInputs();

            MessageBox.Show("Subscriber added successfully.", "Done",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void dgvSubscribers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            Subscriber sub = (Subscriber)dgvSubscribers.Rows[e.RowIndex].DataBoundItem;

            selectedId = sub.Id;
            txtName.Text = sub.FullName;
            txtAddress.Text = sub.Address;
            txtPhone.Text = sub.Phone;
            cmbAmperes.SelectedItem = sub.Amperes;
            dtpStartDate.Value = sub.StartDate;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Select a subscriber from the table first.", "No selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidateInputs()) return;

            string phone = txtPhone.Text.Trim();

            if (DataStore.Subscribers.Any(s => s.Phone == phone && s.Id != selectedId))
            {
                MessageBox.Show("Another subscriber already uses this phone number.", "Duplicate",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Subscriber? sub = DataStore.Subscribers.FirstOrDefault(s => s.Id == selectedId);
            if (sub == null) return;

            sub.FullName = txtName.Text.Trim();
            sub.Address = txtAddress.Text.Trim();
            sub.Phone = phone;
            sub.Amperes = (int)cmbAmperes.SelectedItem!;
            sub.StartDate = dtpStartDate.Value.Date;

            RefreshGrid();
            ClearInputs();

            MessageBox.Show("Subscriber updated.", "Done",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Select a subscriber from the table first.", "No selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int billCount = DataStore.Bills.Count(b => b.SubscriberId == selectedId);

            string message = billCount > 0
                ? $"This subscriber has {billCount} bill(s). Deleting will remove them too. Continue?"
                : "Are you sure you want to delete this subscriber?";

            var answer = MessageBox.Show(message, "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes) return;

            DataStore.Bills.RemoveAll(b => b.SubscriberId == selectedId);
            DataStore.Subscribers.RemoveAll(s => s.Id == selectedId);

            RefreshGrid();
            ClearInputs();
        }
    }
}
