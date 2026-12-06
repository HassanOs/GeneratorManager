using GeneratorManager.Data;

namespace GeneratorManager
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Welcome, {DataStore.CurrentUser?.FullName}";
        }

        private void btnSubscribers_Click(object sender, EventArgs e)
        {
            using (SubscribersForm form = new SubscribersForm())
            {
                form.ShowDialog();
            }
        }

        private void btnBills_Click(object sender, EventArgs e)
        {
            using (BillsForm form = new BillsForm())
            {
                form.ShowDialog();
            }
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
