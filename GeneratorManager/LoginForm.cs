using GeneratorManager.Data;
using GeneratorManager.Models;

namespace GeneratorManager
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            picLogo.Image = Theme.Logo;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter username and password.", "Missing data",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            User? user = DataStore.Users
                .FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user == null)
            {
                MessageBox.Show("Wrong username or password.", "Login failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                return;
            }

            DataStore.CurrentUser = user;

            MainForm main = new MainForm();
            main.FormClosed += (s, args) =>
            {
                if (DataStore.CurrentUser == null)
                {
                    txtPassword.Clear();
                    this.Show();
                }
                else
                {
                    this.Close();
                }
            };

            this.Hide();
            main.Show();
        }
    }
}
