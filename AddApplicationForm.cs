using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartJobTracker
{
    /// <summary>
    /// Handles both INSERT (app == null) and UPDATE (app != null) for Applications.
    /// </summary>
    public class AddApplicationForm : Form
    {
        private User           _currentUser;
        private JobApplication _app;          // null = new record
        private bool           _isEdit;

        // ── Controls ─────────────────────────────────────────────────────────
        private Label          lblTitle;
        private Label          lblCompany;
        private TextBox        txtCompany;
        private Label          lblJobTitle;
        private TextBox        txtJobTitle;
        private Label          lblDate;
        private DateTimePicker dtpDate;
        private Label          lblStatus;
        private ComboBox       cboStatus;
        private Label          lblNotes;
        private TextBox        txtNotes;
        private Button         btnSave;
        private Button         btnCancel;

        public AddApplicationForm(User user, JobApplication existingApp)
        {
            _currentUser = user;
            _app         = existingApp;
            _isEdit      = existingApp != null;
            BuildUI();

            if (_isEdit) PopulateFields();
        }

        private void BuildUI()
        {
            this.Text            = _isEdit ? "Edit Job Application" : "Add New Job Application";
            this.Size            = new Size(500, 560);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.BackColor       = Color.FromArgb(245, 248, 252);

            lblTitle = new Label
            {
                Text      = _isEdit ? "Edit Application" : "New Job Application",
                Font      = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 56, 100),
                Location  = new Point(20, 20),
                Size      = new Size(450, 30)
            };
            var sep = new Panel
            {
                Location  = new Point(20, 56),
                Size      = new Size(450, 2),
                BackColor = Color.FromArgb(46, 95, 163)
            };

            // Company
            lblCompany = MakeLbl("Company Name *", new Point(20, 70));
            txtCompany = MakeTxt(new Point(20, 92), new Size(450, 28));

            // Job Title
            lblJobTitle = MakeLbl("Job Title *", new Point(20, 135));
            txtJobTitle = MakeTxt(new Point(20, 157), new Size(450, 28));

            // Date
            lblDate = MakeLbl("Date Applied", new Point(20, 200));
            dtpDate = new DateTimePicker
            {
                Location = new Point(20, 222),
                Size     = new Size(210, 28),
                Font     = new Font("Arial", 10),
                Format   = DateTimePickerFormat.Short,
                Value    = DateTime.Today
            };

            // Status
            lblStatus = MakeLbl("Status", new Point(260, 200));
            cboStatus = new ComboBox
            {
                Location      = new Point(260, 222),
                Size          = new Size(210, 28),
                Font          = new Font("Arial", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboStatus.Items.AddRange(JobApplication.Statuses);
            cboStatus.SelectedIndex = 0;

            // Notes
            lblNotes = MakeLbl("Notes (optional)", new Point(20, 268));
            txtNotes = MakeTxt(new Point(20, 290), new Size(450, 90));
            txtNotes.Multiline  = true;
            txtNotes.ScrollBars = ScrollBars.Vertical;

            // Buttons
            btnSave = new Button
            {
                Text      = _isEdit ? "Update Application" : "Save Application",
                Location  = new Point(20, 410),
                Size      = new Size(210, 40),
                Font      = new Font("Arial", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(31, 56, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += btnSave_Click;

            btnCancel = new Button
            {
                Text      = "Cancel",
                Location  = new Point(260, 410),
                Size      = new Size(210, 40),
                Font      = new Font("Arial", 11),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(31, 56, 100),
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(31, 56, 100);
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            this.Controls.AddRange(new Control[] {
                lblTitle, sep,
                lblCompany, txtCompany,
                lblJobTitle, txtJobTitle,
                lblDate, dtpDate,
                lblStatus, cboStatus,
                lblNotes, txtNotes,
                btnSave, btnCancel
            });
        }

        private void PopulateFields()
        {
            txtCompany.Text  = _app.CompanyName;
            txtJobTitle.Text = _app.JobTitle;
            dtpDate.Value    = _app.DateApplied;
            cboStatus.Text   = _app.Status;
            txtNotes.Text    = _app.Notes;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string company = txtCompany.Text.Trim();
            string title   = txtJobTitle.Text.Trim();
            string status  = cboStatus.SelectedItem?.ToString() ?? "Applied";
            string notes   = txtNotes.Text.Trim();
            DateTime date  = dtpDate.Value;

            if (string.IsNullOrWhiteSpace(company))
            { MessageBox.Show("Company Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (string.IsNullOrWhiteSpace(title))
            { MessageBox.Show("Job Title is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            try
            {
                if (_isEdit)
                {
                    _app.CompanyName = company;
                    _app.JobTitle    = title;
                    _app.DateApplied = date;
                    _app.Status      = status;
                    _app.Notes       = notes;

                    int rows = DatabaseHelper.UpdateApplication(_app);
                    if (rows > 0)
                        MessageBox.Show("Application updated successfully.", "Updated",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    JobApplication newApp = new JobApplication
                    {
                        CompanyName = company,
                        JobTitle    = title,
                        DateApplied = date,
                        Status      = status,
                        Notes       = notes,
                        UserId      = _currentUser.UserId
                    };
                    int newId = DatabaseHelper.AddApplication(newApp);
                    if (newId > 0)
                        MessageBox.Show("Application (ID: " + newId + ") added successfully.", "Saved",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save failed:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Helpers ───────────────────────────────────────────────────────────
        private static Label MakeLbl(string text, Point location)
            => new Label { Text = text, Font = new Font("Arial", 9, FontStyle.Bold),
                           Location = location, Size = new Size(450, 20) };

        private static TextBox MakeTxt(Point location, Size size)
            => new TextBox { Location = location, Size = size, Font = new Font("Arial", 10) };
    }
}
