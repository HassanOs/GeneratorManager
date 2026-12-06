using GeneratorManager.Data;

namespace GeneratorManager
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            picLogo.Image = Theme.Logo;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Welcome, {DataStore.CurrentUser?.FullName}";
            RefreshStats();
        }

        private void RefreshStats()
        {
            DateTime now = DateTime.Now;

            var monthBills = DataStore.Bills
                .Where(b => b.Month == now.Month && b.Year == now.Year)
                .ToList();

            lblTotalSubscribers.Text = $"Subscribers: {DataStore.Subscribers.Count}";
            lblUnpaidBills.Text = $"Unpaid bills: {DataStore.Bills.Count(b => !b.IsPaid)}";
            lblMonthKwh.Text = $"kWh this month: {monthBills.Sum(b => b.KwhUsed)}";
            lblMonthBilled.Text = $"Billed this month: {monthBills.Sum(b => b.Amount):0.00} $";
            lblMonthCollected.Text = $"Collected this month: {monthBills.Where(b => b.IsPaid).Sum(b => b.Amount):0.00} $";

            var unpaid = DataStore.Bills
                .Where(b => !b.IsPaid)
                .GroupBy(b => b.SubscriberId)
                .Select(g => new
                {
                    Subscriber = DataStore.Subscribers.First(s => s.Id == g.Key).FullName,
                    UnpaidBills = g.Count(),
                    TotalDue = g.Sum(b => b.Amount)
                })
                .OrderByDescending(x => x.TotalDue)
                .ToList();

            dgvUnpaid.DataSource = unpaid;
            dgvUnpaid.Columns["TotalDue"].DefaultCellStyle.Format = "0.00 $";
        }

        private void btnSubscribers_Click(object sender, EventArgs e)
        {
            using (SubscribersForm form = new SubscribersForm())
            {
                form.ShowDialog();
            }
            RefreshStats();
        }

        private void btnBills_Click(object sender, EventArgs e)
        {
            using (BillsForm form = new BillsForm())
            {
                form.ShowDialog();
            }
            RefreshStats();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var answer = MessageBox.Show("Are you sure you want to log out?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                DataStore.CurrentUser = null;
                this.Close();
            }
        }
    }
}
