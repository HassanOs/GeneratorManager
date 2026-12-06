using GeneratorManager.Data;
using GeneratorManager.Models;

namespace GeneratorManager
{
    public partial class BillsForm : Form
    {
        private int selectedBillId = -1;

        public BillsForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            Theme.AddHeader(this, "Bills & Payments");
        }

        private void BillsForm_Load(object sender, EventArgs e)
        {
            cmbSubscriber.DisplayMember = "FullName";
            cmbSubscriber.ValueMember = "Id";
            cmbSubscriber.DataSource = DataStore.Subscribers.OrderBy(s => s.FullName).ToList();

            nudMonth.Value = DateTime.Now.Month;
            nudYear.Value = DateTime.Now.Year;
            txtFeePerAmp.Text = DataStore.CurrentFeePerAmp.ToString();
            txtPricePerKwh.Text = DataStore.CurrentPricePerKwh.ToString();

            cmbStatus.Items.AddRange(new object[] { "All", "Paid", "Unpaid" });
            cmbStatus.SelectedIndex = 0;

            RefreshGrid();
            FillPreviousReading();
        }

        private void RefreshGrid()
        {
            string key = txtSearch.Text.Trim().ToLower();
            string status = cmbStatus.SelectedItem?.ToString() ?? "All";

            var result = (from b in DataStore.Bills
                          join s in DataStore.Subscribers on b.SubscriberId equals s.Id
                          where s.FullName.ToLower().Contains(key)
                          where status == "All"
                             || (status == "Paid" && b.IsPaid)
                             || (status == "Unpaid" && !b.IsPaid)
                          orderby b.Year descending, b.Month descending, s.FullName
                          select new
                          {
                              b.Id,
                              Subscriber = s.FullName,
                              s.Amperes,
                              Period = $"{b.Month:00}/{b.Year}",
                              Previous = b.PreviousReading,
                              Current = b.CurrentReading,
                              Kwh = b.KwhUsed,
                              b.Amount,
                              Paid = b.IsPaid
                          }).ToList();

            dgvBills.DataSource = null;
            dgvBills.DataSource = result;
            dgvBills.Columns["Amount"].DefaultCellStyle.Format = "0.00 $";
            dgvBills.Columns["Id"].FillWeight = 40;
            dgvBills.Columns["Subscriber"].FillWeight = 170;
            dgvBills.Columns["Paid"].FillWeight = 50;
            dgvBills.Columns["Kwh"].HeaderText = "kWh";
            dgvBills.Columns["Amperes"].HeaderText = "Amps";

            lblTotals.Text = $"{result.Count} bill(s) - Total: {result.Sum(r => r.Amount):0.00} $";
        }

        private void FillPreviousReading()
        {
            if (selectedBillId != -1) return;

            if (cmbSubscriber.SelectedItem is not Subscriber sub)
            {
                txtPrevious.Text = "0";
                return;
            }

            Bill? last = DataStore.Bills
                .Where(b => b.SubscriberId == sub.Id)
                .OrderByDescending(b => b.Year)
                .ThenByDescending(b => b.Month)
                .FirstOrDefault();

            txtPrevious.Text = (last?.CurrentReading ?? 0).ToString();
        }

        private bool TryReadInputs(out int previous, out int current, out decimal fee, out decimal price)
        {
            previous = current = 0;
            fee = price = 0;

            if (cmbSubscriber.SelectedItem is not Subscriber)
            {
                MessageBox.Show("Please select a subscriber.", "Missing data",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtPrevious.Text, out previous) || !int.TryParse(txtCurrent.Text, out current))
            {
                MessageBox.Show("Readings must be whole numbers.", "Invalid reading",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (current < previous)
            {
                MessageBox.Show("Current reading can't be less than the previous reading.", "Invalid reading",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txtFeePerAmp.Text, out fee) || !decimal.TryParse(txtPricePerKwh.Text, out price)
                || fee < 0 || price < 0)
            {
                MessageBox.Show("Please enter valid prices.", "Invalid price",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearInputs()
        {
            selectedBillId = -1;
            cmbSubscriber.Enabled = nudMonth.Enabled = nudYear.Enabled = true;
            nudMonth.Value = DateTime.Now.Month;
            nudYear.Value = DateTime.Now.Year;
            txtCurrent.Clear();
            txtFeePerAmp.Text = DataStore.CurrentFeePerAmp.ToString();
            txtPricePerKwh.Text = DataStore.CurrentPricePerKwh.ToString();
            dgvBills.ClearSelection();
            FillPreviousReading();
        }

        private void btnAddBill_Click(object sender, EventArgs e)
        {
            if (!TryReadInputs(out int previous, out int current, out decimal fee, out decimal price)) return;

            Subscriber sub = (Subscriber)cmbSubscriber.SelectedItem!;
            int month = (int)nudMonth.Value;
            int year = (int)nudYear.Value;

            if (DataStore.Bills.Any(b => b.SubscriberId == sub.Id && b.Month == month && b.Year == year))
            {
                MessageBox.Show("This subscriber already has a bill for this month.", "Duplicate",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Bill bill = new Bill
            {
                Id = DataStore.NextBillId(),
                SubscriberId = sub.Id,
                Month = month,
                Year = year,
                PreviousReading = previous,
                CurrentReading = current,
                FeePerAmp = fee,
                PricePerKwh = price,
                IsPaid = false
            };

            bill.CalculateAmount(sub.Amperes);
            DataStore.Bills.Add(bill);

            DataStore.CurrentFeePerAmp = fee;
            DataStore.CurrentPricePerKwh = price;

            RefreshGrid();
            ClearInputs();

            MessageBox.Show($"Bill added. Amount: {bill.Amount:0.00} $", "Done",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void dgvBills_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int id = (int)dgvBills.Rows[e.RowIndex].Cells["Id"].Value;
            Bill? bill = DataStore.Bills.FirstOrDefault(b => b.Id == id);
            if (bill == null) return;

            selectedBillId = bill.Id;

            cmbSubscriber.SelectedValue = bill.SubscriberId;
            nudMonth.Value = bill.Month;
            nudYear.Value = bill.Year;
            cmbSubscriber.Enabled = nudMonth.Enabled = nudYear.Enabled = false;

            txtPrevious.Text = bill.PreviousReading.ToString();
            txtCurrent.Text = bill.CurrentReading.ToString();
            txtFeePerAmp.Text = bill.FeePerAmp.ToString();
            txtPricePerKwh.Text = bill.PricePerKwh.ToString();
        }

        private Bill? GetSelectedBill()
        {
            if (selectedBillId == -1)
            {
                MessageBox.Show("Select a bill from the table first.", "No selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }

            return DataStore.Bills.FirstOrDefault(b => b.Id == selectedBillId);
        }

        private void btnUpdateBill_Click(object sender, EventArgs e)
        {
            Bill? bill = GetSelectedBill();
            if (bill == null) return;

            if (bill.IsPaid)
            {
                MessageBox.Show("Paid bills can't be edited.", "Not allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryReadInputs(out _, out int current, out decimal fee, out decimal price)) return;

            Subscriber sub = DataStore.Subscribers.First(s => s.Id == bill.SubscriberId);

            bill.CurrentReading = current;
            bill.FeePerAmp = fee;
            bill.PricePerKwh = price;
            bill.CalculateAmount(sub.Amperes);

            RefreshGrid();
            ClearInputs();

            MessageBox.Show($"Bill updated. New amount: {bill.Amount:0.00} $", "Done",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDeleteBill_Click(object sender, EventArgs e)
        {
            Bill? bill = GetSelectedBill();
            if (bill == null) return;

            var answer = MessageBox.Show("Are you sure you want to delete this bill?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes) return;

            DataStore.Bills.Remove(bill);
            RefreshGrid();
            ClearInputs();
        }

        private void btnMarkPaid_Click(object sender, EventArgs e)
        {
            Bill? bill = GetSelectedBill();
            if (bill == null) return;

            if (bill.IsPaid)
            {
                MessageBox.Show("This bill is already paid.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bill.IsPaid = true;
            bill.PaymentDate = DateTime.Now;

            RefreshGrid();
            ClearInputs();

            MessageBox.Show("Payment recorded.", "Done",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void cmbSubscriber_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillPreviousReading();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }
    }
}
