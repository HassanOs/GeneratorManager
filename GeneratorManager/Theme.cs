namespace GeneratorManager
{
    public static class Theme
    {
        public static readonly Color Primary = ColorTranslator.FromHtml("#1E2A38");
        public static readonly Color Accent = ColorTranslator.FromHtml("#F5A623");
        public static readonly Color Background = ColorTranslator.FromHtml("#F4F6F8");
        public static readonly Color Danger = ColorTranslator.FromHtml("#D9534F");
        public static readonly Color RowAlt = ColorTranslator.FromHtml("#FBF3E4");

        public static Image? Logo => LoadImage("logo.png");

        public static void Apply(Form form)
        {
            form.BackColor = Background;

            string iconPath = Path.Combine(AppContext.BaseDirectory, "Images", "logo.ico");
            if (File.Exists(iconPath))
            {
                form.Icon = new Icon(iconPath);
            }

            StyleControls(form.Controls);
        }

        public static void AddHeader(Form form, string title)
        {
            int height = form.LogicalToDeviceUnits(50);

            foreach (Control c in form.Controls)
            {
                c.Top += height;
            }
            form.ClientSize = new Size(form.ClientSize.Width, form.ClientSize.Height + height);

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = height,
                BackColor = Primary
            };

            PictureBox logo = new PictureBox
            {
                Image = Logo,
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(height - 16, height - 16),
                Location = new Point(12, 8)
            };

            Label lblHeader = new Label
            {
                Text = title,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = false,
                UseMnemonic = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(height, 0),
                Size = new Size(form.ClientSize.Width - height, height)
            };

            header.Controls.Add(logo);
            header.Controls.Add(lblHeader);
            form.Controls.Add(header);
        }

        private static void StyleControls(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                if (c is Button button)
                {
                    StyleButton(button);
                }
                else if (c is DataGridView grid)
                {
                    StyleGrid(grid);
                }

                if (c.HasChildren)
                {
                    StyleControls(c.Controls);
                }
            }
        }

        private static void StyleButton(Button b)
        {
            bool danger = b.Name.Contains("Delete") || b.Name.Contains("Logout");

            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.Cursor = Cursors.Hand;
            b.BackColor = danger ? Danger : Accent;
            b.ForeColor = danger ? Color.White : Primary;
            b.Font = new Font(b.Font, FontStyle.Bold);
        }

        private static void StyleGrid(DataGridView g)
        {
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.RowHeadersVisible = false;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersDefaultCellStyle.BackColor = Primary;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font(g.Font, FontStyle.Bold);
            g.DefaultCellStyle.SelectionBackColor = Accent;
            g.DefaultCellStyle.SelectionForeColor = Primary;
            g.AlternatingRowsDefaultCellStyle.BackColor = RowAlt;
        }

        private static Image? LoadImage(string fileName)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Images", fileName);
            return File.Exists(path) ? Image.FromFile(path) : null;
        }
    }
}
