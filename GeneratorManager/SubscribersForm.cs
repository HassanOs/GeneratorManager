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
        }

        private void SubscribersForm_Load(object sender, EventArgs e)
        {
            cmbAmperes.Items.AddRange(new object[] { 5, 10, 15, 20, 25, 30 });
            cmbAmperes.SelectedIndex = 0;
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgvSubscribers.DataSource = null;
            dgvSubscribers.DataSource = DataStore.Subscribers.ToList();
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
    }
}
