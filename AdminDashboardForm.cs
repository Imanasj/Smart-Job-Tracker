using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SmartJobTracker
{
    /// <summary>
    /// Admin landing screen (NEW in Deliverable III). Lets an Admin-role user
    /// browse every registered user and every application in the system, and
    /// open the system-wide Reports form.
    /// </summary>
    public class AdminDashboardForm : Form
    {
        private readonly User _admin;
        private DataGridView gridUsers;
        private DataGridView gridApps;
        private Button btnReports;
        private Button btnLogout;
        private Label lblWelcome;

        public AdminDashboardForm(User admin)
        {
            _admin = admin;
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            this.Text = "Smart Job Tracker — Admin Console";
            this.Size = new Size(940, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.FormClosed += (s, e) => Application.Exit();

            lblWelcome = new Label
            {
                Text = "Admin Console — signed in as " + _admin.FullName,
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 56, 100),
                Dock = DockStyle.Top,
                Height = 40,
                Padding = new Padding(12, 10, 0, 0)
            };

            Panel topButtons = new Panel { Dock = DockStyle.Top, Height = 50 };
            btnReports = new Button
            {
                Text = "Open System Reports",
                Location = new Point(12, 8),
                Size = new Size(180, 34),
                Font = new Font("Arial", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(31, 56, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnReports.Click += (s, e) => new ReportsForm(_admin).Show();

            btnLogout = new Button
            {
                Text = "Log Out",
                Location = new Point(200, 8),
                Size = new Size(100, 34),
                Font = new Font("Arial", 9),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(31, 56, 100),
                FlatStyle = FlatStyle.Flat
            };
            btnLogout.Click += (s, e) =>
            {
                LoginForm login = new LoginForm();
                login.Show();
                this.Close();
            };
            topButtons.Controls.AddRange(new Control[] { btnReports, btnLogout });

            Label lblUsersHeader = new Label
            {
                Text = "Registered Users",
                Font = new Font("Arial", 11, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 28,
                Padding = new Padding(12, 6, 0, 0)
            };
            gridUsers = new DataGridView
            {
                Dock = DockStyle.Top,
                Height = 220,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Arial", 9)
            };

            Label lblAppsHeader = new Label
            {
                Text = "All Job Applications (System-Wide)",
                Font = new Font("Arial", 11, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 28,
                Padding = new Padding(12, 6, 0, 0)
            };
            gridApps = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Arial", 9)
            };

            // Add bottom-up so DockStyle.Top stacking reads top-to-bottom correctly
            this.Controls.Add(gridApps);
            this.Controls.Add(lblAppsHeader);
            this.Controls.Add(gridUsers);
            this.Controls.Add(lblUsersHeader);
            this.Controls.Add(topButtons);
            this.Controls.Add(lblWelcome);
        }

        private void LoadData()
        {
            try
            {
                DataTable users = DatabaseHelper.GetAllUsersForAdmin();
                gridUsers.DataSource = users;

                DataTable apps = DatabaseHelper.GetAllApplicationsForAdmin();
                gridApps.DataSource = apps;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load admin data:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
