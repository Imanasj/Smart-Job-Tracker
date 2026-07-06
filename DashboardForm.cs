using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SmartJobTracker
{
    public class DashboardForm : Form
    {
        private User _currentUser;

        // ── Controls ──────────────────────────────────────────────────────────
        private Panel        pnlHeader;
        private Label        lblAppTitle;
        private Label        lblWelcome;
        private Button       btnLogout;

        private TextBox      txtSearch;
        private ComboBox     cboStatusFilter;
        private Button       btnSearch;
        private Button       btnClear;
        private Button       btnAddNew;
        private Button       btnEdit;
        private Button       btnDelete;
        private Button       btnSchedule;
        private Label        lblCount;

        private DataGridView dgvApplications;

        // Summary counts
        private Panel  pnlSummary;
        private Label  lblApplied, lblInterview, lblOffer, lblRejected;

        public DashboardForm(User user)
        {
            _currentUser = user;
            BuildUI();
            lblWelcome.Text = "Welcome back, " + _currentUser.GetFirstName() + "!";
            LoadApplications();
            LoadSummary();
        }

        private void BuildUI()
        {
            this.Text          = "Smart Job Tracker — Dashboard";
            this.Size          = new Size(1050, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor     = Color.FromArgb(245, 248, 252);
            this.FormClosed   += (s, e) => Application.Exit();

            // ── Header ────────────────────────────────────────────────────────
            pnlHeader = new Panel
            {
                Location  = new Point(0, 0),
                Size      = new Size(1050, 72),
                BackColor = Color.FromArgb(31, 56, 100)
            };
            lblAppTitle = new Label
            {
                Text      = "Smart Job Application Tracker",
                Font      = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Location  = new Point(20, 10),
                Size      = new Size(600, 30)
            };
            lblWelcome = new Label
            {
                Text      = "Welcome!",
                Font      = new Font("Arial", 10),
                ForeColor = Color.FromArgb(168, 200, 232),
                Location  = new Point(20, 44),
                Size      = new Size(600, 20)
            };
            btnLogout = new Button
            {
                Text      = "Logout",
                Location  = new Point(940, 20),
                Size      = new Size(90, 32),
                Font      = new Font("Arial", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(183, 28, 28),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += btnLogout_Click;

            Button btnReports = new Button
            {
                Text      = "My Reports",
                Location  = new Point(820, 20),
                Size      = new Size(110, 32),
                Font      = new Font("Arial", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 95, 163),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.Click += (s, e) => new ReportsForm(_currentUser).Show();

            pnlHeader.Controls.AddRange(new Control[] { lblAppTitle, lblWelcome, btnReports, btnLogout });

            // ── Summary cards ─────────────────────────────────────────────────
            pnlSummary = new Panel
            {
                Location  = new Point(20, 84),
                Size      = new Size(1010, 60),
                BackColor = Color.Transparent
            };
            lblApplied   = MakeSummaryCard(pnlSummary, "Applied",   Color.FromArgb(31, 56, 100),  new Point(0, 0));
            lblInterview = MakeSummaryCard(pnlSummary, "Interview", Color.FromArgb(46, 125, 50),  new Point(258, 0));
            lblOffer     = MakeSummaryCard(pnlSummary, "Offer",     Color.FromArgb(2, 100, 64),   new Point(516, 0));
            lblRejected  = MakeSummaryCard(pnlSummary, "Rejected",  Color.FromArgb(183, 28, 28),  new Point(774, 0));

            // ── Search toolbar ────────────────────────────────────────────────
            var lblSearchLabel = new Label
            {
                Text     = "Search:",
                Font     = new Font("Arial", 9, FontStyle.Bold),
                Location = new Point(20, 160),
                Size     = new Size(60, 26),
                TextAlign = ContentAlignment.MiddleLeft
            };
            txtSearch = new TextBox
            {
                Location = new Point(82, 158),
                Size     = new Size(260, 28),
                Font     = new Font("Arial", 10),
                Text     = ""
            };
            txtSearch.TextChanged += (s, e) => LoadApplications();

            var lblFilter = new Label
            {
                Text     = "Status:",
                Font     = new Font("Arial", 9, FontStyle.Bold),
                Location = new Point(355, 160),
                Size     = new Size(55, 26),
                TextAlign = ContentAlignment.MiddleLeft
            };
            cboStatusFilter = new ComboBox
            {
                Location      = new Point(412, 158),
                Size          = new Size(130, 28),
                Font          = new Font("Arial", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboStatusFilter.Items.AddRange(new object[] { "All", "Applied", "Interview", "Offer", "Rejected" });
            cboStatusFilter.SelectedIndex = 0;
            cboStatusFilter.SelectedIndexChanged += (s, e) => LoadApplications();

            btnAddNew = MakeToolButton("+ Add",     new Point(560, 155), Color.FromArgb(46, 95, 163));
            btnEdit   = MakeToolButton("✎ Edit",    new Point(650, 155), Color.FromArgb(100, 100, 100));
            btnDelete = MakeToolButton("✕ Delete",  new Point(740, 155), Color.FromArgb(183, 28, 28));
            btnSchedule = MakeToolButton("📅 Interview", new Point(830, 155), Color.FromArgb(2, 100, 64));
            btnSchedule.Size = new Size(125, 32);

            btnAddNew.Click   += btnAddNew_Click;
            btnEdit.Click     += btnEdit_Click;
            btnDelete.Click   += btnDelete_Click;
            btnSchedule.Click += btnSchedule_Click;

            lblCount = new Label
            {
                Text      = "",
                Font      = new Font("Arial", 9),
                ForeColor = Color.Gray,
                Location  = new Point(20, 194),
                Size      = new Size(400, 20)
            };

            // ── DataGridView ──────────────────────────────────────────────────
            dgvApplications = new DataGridView
            {
                Location                = new Point(20, 218),
                Size                    = new Size(1010, 400),
                Font                    = new Font("Arial", 9),
                BackgroundColor         = Color.White,
                BorderStyle             = BorderStyle.Fixed3D,
                RowHeadersVisible       = false,
                AllowUserToAddRows      = false,
                AllowUserToDeleteRows   = false,
                AutoSizeColumnsMode     = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode           = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly                = true,
                MultiSelect             = false
            };
            dgvApplications.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 56, 100);
            dgvApplications.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvApplications.ColumnHeadersDefaultCellStyle.Font      = new Font("Arial", 9, FontStyle.Bold);
            dgvApplications.EnableHeadersVisualStyles               = false;
            dgvApplications.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(230, 240, 250);

            this.Controls.AddRange(new Control[] {
                pnlHeader, pnlSummary,
                lblSearchLabel, txtSearch,
                lblFilter, cboStatusFilter,
                btnAddNew, btnEdit, btnDelete, btnSchedule,
                lblCount, dgvApplications
            });
        }

        // ── Data loading ──────────────────────────────────────────────────────

        private void LoadApplications()
        {
            try
            {
                string kw     = txtSearch.Text.Trim();
                string filter = cboStatusFilter.SelectedItem?.ToString() ?? "All";

                DataTable dt = DatabaseHelper.GetApplications(_currentUser.UserId, kw, filter);
                dgvApplications.DataSource = dt;

                // Style columns
                if (dgvApplications.Columns["ApplicationId"] != null)
                    dgvApplications.Columns["ApplicationId"].HeaderText = "ID";
                if (dgvApplications.Columns["CompanyName"] != null)
                    dgvApplications.Columns["CompanyName"].HeaderText = "Company";
                if (dgvApplications.Columns["JobTitle"] != null)
                    dgvApplications.Columns["JobTitle"].HeaderText = "Job Title";
                if (dgvApplications.Columns["DateApplied"] != null)
                    dgvApplications.Columns["DateApplied"].HeaderText = "Date Applied";
                if (dgvApplications.Columns["Status"] != null)
                    dgvApplications.Columns["Status"].HeaderText = "Status";
                if (dgvApplications.Columns["Notes"] != null)
                    dgvApplications.Columns["Notes"].HeaderText = "Notes";

                lblCount.Text = dt.Rows.Count + " application(s) shown";

                // Color-code Status cells
                foreach (DataGridViewRow row in dgvApplications.Rows)
                {
                    if (row.IsNewRow) continue;
                    if (dgvApplications.Columns["Status"] == null) continue;
                    string st = row.Cells["Status"].Value?.ToString() ?? "";
                    row.Cells["Status"].Style.BackColor = GetStatusColor(st);
                    row.Cells["Status"].Style.ForeColor = Color.White;
                    row.Cells["Status"].Style.Font = new Font("Arial", 9, FontStyle.Bold);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load applications:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSummary()
        {
            try
            {
                DataTable dt = DatabaseHelper.GetStatusSummary(_currentUser.UserId);
                int applied = 0, interview = 0, offer = 0, rejected = 0;
                foreach (DataRow row in dt.Rows)
                {
                    string st = row["Status"].ToString();
                    int cnt   = Convert.ToInt32(row["Total"]);
                    if (st == "Applied")   applied   = cnt;
                    if (st == "Interview") interview = cnt;
                    if (st == "Offer")     offer     = cnt;
                    if (st == "Rejected")  rejected  = cnt;
                }
                lblApplied.Text   = "Applied\n" + applied;
                lblInterview.Text = "Interview\n" + interview;
                lblOffer.Text     = "Offer\n" + offer;
                lblRejected.Text  = "Rejected\n" + rejected;
            }
            catch { /* Summary not critical */ }
        }

        // ── Event handlers ────────────────────────────────────────────────────

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            AddApplicationForm f = new AddApplicationForm(_currentUser, null);
            if (f.ShowDialog(this) == DialogResult.OK)
            {
                LoadApplications();
                LoadSummary();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int id = GetSelectedApplicationId();
            if (id < 0) { MessageBox.Show("Please select an application to edit.", "Select Row"); return; }

            JobApplication app = DatabaseHelper.FindApplicationById(id);
            if (app == null) return;

            AddApplicationForm f = new AddApplicationForm(_currentUser, app);
            if (f.ShowDialog(this) == DialogResult.OK)
            {
                LoadApplications();
                LoadSummary();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = GetSelectedApplicationId();
            if (id < 0) { MessageBox.Show("Please select an application to delete.", "Select Row"); return; }

            DialogResult r = MessageBox.Show(
                "Delete this application and all linked interviews?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (r == DialogResult.Yes)
            {
                try
                {
                    DatabaseHelper.DeleteApplication(id);
                    MessageBox.Show("Application deleted successfully.", "Deleted",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadApplications();
                    LoadSummary();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Delete failed:\n" + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSchedule_Click(object sender, EventArgs e)
        {
            int id = GetSelectedApplicationId();
            if (id < 0)
            {
                // Open interview form for all interviews (no pre-selected app)
                new InterviewForm(_currentUser, -1).ShowDialog(this);
                return;
            }
            new InterviewForm(_currentUser, id).ShowDialog(this);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Log out?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                == DialogResult.Yes)
            {
                new LoginForm().Show();
                this.Close();
            }
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        private int GetSelectedApplicationId()
        {
            if (dgvApplications.SelectedRows.Count == 0) return -1;
            object val = dgvApplications.SelectedRows[0].Cells["ApplicationId"].Value;
            if (val == null) return -1;
            return Convert.ToInt32(val);
        }

        private static Color GetStatusColor(string status)
        {
            if (status == "Interview") return Color.FromArgb(46, 125, 50);
            if (status == "Offer")     return Color.FromArgb(2, 100, 64);
            if (status == "Rejected")  return Color.FromArgb(183, 28, 28);
            return Color.FromArgb(31, 56, 100);
        }

        private static Label MakeSummaryCard(Panel parent, string text, Color color, Point location)
        {
            Panel card = new Panel
            {
                Location  = location,
                Size      = new Size(240, 54),
                BackColor = color
            };
            Label lbl = new Label
            {
                Text      = text + "\n0",
                Font      = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            card.Controls.Add(lbl);
            parent.Controls.Add(card);
            return lbl;
        }

        private static Button MakeToolButton(string text, Point location, Color color)
        {
            Button b = new Button
            {
                Text      = text,
                Location  = location,
                Size      = new Size(82, 32),
                Font      = new Font("Arial", 9, FontStyle.Bold),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }
    }
}
