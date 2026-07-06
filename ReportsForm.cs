using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SmartJobTracker
{
    /// <summary>
    /// Output Reports form (NEW in Deliverable III).
    /// Shows a Summary Report (counts by status) and an Exception Report
    /// (stale applications needing follow-up), plus Upcoming Interviews.
    /// When opened by an Admin, also shows system-wide reports across all users.
    /// </summary>
    public class ReportsForm : Form
    {
        private readonly User _user;
        private TabControl tabs;

        public ReportsForm(User user)
        {
            _user = user;
            BuildUI();
            LoadReports();
        }

        private void BuildUI()
        {
            this.Text = _user.IsAdmin() ? "Reports — Admin (System-Wide)" : "My Reports";
            this.Size = new Size(820, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            tabs = new TabControl { Dock = DockStyle.Fill, Font = new Font("Arial", 10) };
            this.Controls.Add(tabs);
        }

        private void LoadReports()
        {
            // 1) Summary Report — counts by status
            DataTable summary = _user.IsAdmin()
                ? DatabaseHelper.GetSystemWideStatusSummary()
                : DatabaseHelper.GetStatusSummary(_user.UserId);
            AddTab("Summary Report", summary,
                "Number of applications grouped by status" + (_user.IsAdmin() ? " (all users)." : "."));

            // 2) Exception Report — stale applications needing follow-up (user-level; also shown to admin per their own data)
            DataTable exceptions = DatabaseHelper.GetExceptionReport(_user.UserId);
            AddTab("Exception Report", exceptions,
                "Applications older than 14 days, still \"Applied\", with no interview booked.");

            // 3) Upcoming Interviews
            DataTable upcoming = DatabaseHelper.GetUpcomingInterviews(_user.UserId);
            AddTab("Upcoming Interviews", upcoming,
                "Interviews scheduled in the next 7 days.");

            // 4) Admin-only: every application across every user
            if (_user.IsAdmin())
            {
                DataTable allApps = DatabaseHelper.GetAllApplicationsForAdmin();
                AddTab("All Applications (Admin)", allApps,
                    "Every job application in the system, with its owner.");
            }
        }

        private void AddTab(string title, DataTable data, string caption)
        {
            TabPage page = new TabPage(title);

            Label lblCaption = new Label
            {
                Text = caption,
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Arial", 9, FontStyle.Italic),
                ForeColor = Color.DimGray,
                Padding = new Padding(8, 8, 8, 0)
            };

            DataGridView grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                DataSource = data,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                Font = new Font("Arial", 9)
            };

            Label lblEmpty = new Label
            {
                Text = "No records found for this report.",
                Dock = DockStyle.Top,
                Height = 26,
                Visible = data.Rows.Count == 0,
                Font = new Font("Arial", 9, FontStyle.Italic),
                ForeColor = Color.Gray,
                Padding = new Padding(8, 0, 0, 0)
            };

            page.Controls.Add(grid);
            page.Controls.Add(lblEmpty);
            page.Controls.Add(lblCaption);
            tabs.TabPages.Add(page);
        }
    }
}
