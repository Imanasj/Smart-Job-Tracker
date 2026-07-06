using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SmartJobTracker
{
    /// <summary>
    /// Interview Scheduler form — full CRUD (Add, Search, Update, Delete).
    /// Opened from DashboardForm. If preselectedAppId > 0, pre-fills the Application combo.
    /// </summary>
    public class InterviewForm : Form
    {
        private User _currentUser;
        private int  _preselectedAppId;

        // ── Controls ─────────────────────────────────────────────────────────
        private Panel        pnlHeader;
        private Label        lblTitle;

        // Input section
        private Label        lblInterviewId;
        private TextBox      txtInterviewId;
        private Label        lblApplication;
        private ComboBox     cboApplication;
        private Label        lblDate;
        private DateTimePicker dtpDate;
        private Label        lblTime;
        private DateTimePicker dtpTime;
        private Label        lblType;
        private ComboBox     cboType;
        private Label        lblNotes;
        private TextBox      txtNotes;

        // Buttons
        private Button btnAdd;
        private Button btnSearch;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;

        // Grid
        private DataGridView dgvInterviews;
        private Label        lblCount;

        public InterviewForm(User user, int preselectedAppId)
        {
            _currentUser       = user;
            _preselectedAppId  = preselectedAppId;
            BuildUI();
            LoadApplicationsCombo();
            LoadInterviews();

            if (_preselectedAppId > 0)
                PreSelectApplication(_preselectedAppId);
        }

        private void BuildUI()
        {
            this.Text            = "Interview Scheduler";
            this.Size            = new Size(980, 700);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.BackColor       = Color.FromArgb(245, 248, 252);

            // ── Header ────────────────────────────────────────────────────────
            pnlHeader = new Panel
            {
                Location  = new Point(0, 0),
                Size      = new Size(980, 55),
                BackColor = Color.FromArgb(2, 100, 64)
            };
            lblTitle = new Label
            {
                Text      = "Interview Scheduler — Add · Search · Update · Delete",
                Font      = new Font("Arial", 13, FontStyle.Bold),
                ForeColor = Color.White,
                Location  = new Point(20, 12),
                Size      = new Size(940, 28)
            };
            pnlHeader.Controls.Add(lblTitle);

            // ── Input fields ──────────────────────────────────────────────────
            // Interview ID (for Search/Update/Delete)
            MakeLabel("Interview ID (for Search / Update / Delete):", new Point(20, 72));
            txtInterviewId = new TextBox
            {
                Location = new Point(300, 70),
                Size     = new Size(100, 26),
                Font     = new Font("Arial", 10)
            };

            // Application combo
            MakeLabel("Linked Application:", new Point(20, 108));
            cboApplication = new ComboBox
            {
                Location      = new Point(180, 106),
                Size          = new Size(380, 26),
                Font          = new Font("Arial", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Date
            MakeLabel("Interview Date:", new Point(580, 108));
            dtpDate = new DateTimePicker
            {
                Location = new Point(700, 106),
                Size     = new Size(145, 26),
                Font     = new Font("Arial", 10),
                Format   = DateTimePickerFormat.Short,
                Value    = DateTime.Today
            };

            // Time
            MakeLabel("Time:", new Point(20, 144));
            dtpTime = new DateTimePicker
            {
                Location    = new Point(180, 142),
                Size        = new Size(150, 26),
                Font        = new Font("Arial", 10),
                Format      = DateTimePickerFormat.Time,
                ShowUpDown  = true,
                Value       = DateTime.Today.AddHours(10)
            };

            // Type
            MakeLabel("Interview Type:", new Point(360, 144));
            cboType = new ComboBox
            {
                Location      = new Point(480, 142),
                Size          = new Size(200, 26),
                Font          = new Font("Arial", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboType.Items.AddRange(Interview.Types);
            cboType.SelectedIndex = 0;

            // Notes
            MakeLabel("Notes:", new Point(20, 180));
            txtNotes = new TextBox
            {
                Location    = new Point(180, 178),
                Size        = new Size(770, 60),
                Font        = new Font("Arial", 10),
                Multiline   = true,
                ScrollBars  = ScrollBars.Vertical
            };

            // ── Buttons ───────────────────────────────────────────────────────
            btnAdd    = MakeBtn("Add Interview",    new Point(20, 256),  Color.FromArgb(46, 95, 163));
            btnSearch = MakeBtn("Search by ID",     new Point(190, 256), Color.FromArgb(100, 100, 100));
            btnUpdate = MakeBtn("Update",           new Point(360, 256), Color.FromArgb(31, 56, 100));
            btnDelete = MakeBtn("Delete",           new Point(530, 256), Color.FromArgb(183, 28, 28));
            btnClear  = MakeBtn("Clear Fields",     new Point(700, 256), Color.FromArgb(120, 120, 120));

            btnAdd.Click    += btnAdd_Click;
            btnSearch.Click += btnSearch_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click  += (s, e) => ClearFields();

            // ── Grid ──────────────────────────────────────────────────────────
            lblCount = new Label
            {
                Text      = "",
                Font      = new Font("Arial", 9),
                ForeColor = Color.Gray,
                Location  = new Point(20, 298),
                Size      = new Size(400, 20)
            };

            dgvInterviews = new DataGridView
            {
                Location              = new Point(20, 322),
                Size                  = new Size(940, 320),
                Font                  = new Font("Arial", 9),
                BackgroundColor       = Color.White,
                BorderStyle           = BorderStyle.Fixed3D,
                RowHeadersVisible     = false,
                AllowUserToAddRows    = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode         = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly              = true,
                MultiSelect           = false
            };
            dgvInterviews.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(2, 100, 64);
            dgvInterviews.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvInterviews.ColumnHeadersDefaultCellStyle.Font      = new Font("Arial", 9, FontStyle.Bold);
            dgvInterviews.EnableHeadersVisualStyles               = false;
            dgvInterviews.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(220, 245, 235);
            dgvInterviews.CellClick += dgvInterviews_CellClick;

            this.Controls.AddRange(new Control[] {
                pnlHeader,
                txtInterviewId,
                cboApplication,
                dtpDate, dtpTime,
                cboType,
                txtNotes,
                btnAdd, btnSearch, btnUpdate, btnDelete, btnClear,
                lblCount, dgvInterviews
            });
        }

        // ── Data loading ──────────────────────────────────────────────────────

        private void LoadApplicationsCombo()
        {
            try
            {
                cboApplication.Items.Clear();
                DataTable dt = DatabaseHelper.GetApplications(_currentUser.UserId);
                foreach (DataRow row in dt.Rows)
                {
                    string display = "[" + row["ApplicationId"] + "] " +
                                     row["CompanyName"] + " — " + row["JobTitle"];
                    cboApplication.Items.Add(new ComboItem(Convert.ToInt32(row["ApplicationId"]), display));
                }
                if (cboApplication.Items.Count > 0)
                    cboApplication.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load applications:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadInterviews()
        {
            try
            {
                DataTable dt = DatabaseHelper.GetInterviews(_currentUser.UserId);
                dgvInterviews.DataSource = dt;

                if (dgvInterviews.Columns["InterviewId"]   != null) dgvInterviews.Columns["InterviewId"].HeaderText   = "ID";
                if (dgvInterviews.Columns["ApplicationId"] != null) dgvInterviews.Columns["ApplicationId"].HeaderText = "App ID";
                if (dgvInterviews.Columns["CompanyName"]   != null) dgvInterviews.Columns["CompanyName"].HeaderText   = "Company";
                if (dgvInterviews.Columns["JobTitle"]      != null) dgvInterviews.Columns["JobTitle"].HeaderText      = "Job Title";
                if (dgvInterviews.Columns["InterviewDate"] != null) dgvInterviews.Columns["InterviewDate"].HeaderText = "Date & Time";
                if (dgvInterviews.Columns["InterviewType"] != null) dgvInterviews.Columns["InterviewType"].HeaderText = "Type";
                if (dgvInterviews.Columns["Notes"]         != null) dgvInterviews.Columns["Notes"].HeaderText         = "Notes";

                lblCount.Text = dt.Rows.Count + " interview(s) scheduled";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load interviews:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PreSelectApplication(int appId)
        {
            for (int i = 0; i < cboApplication.Items.Count; i++)
            {
                if (((ComboItem)cboApplication.Items[i]).Id == appId)
                {
                    cboApplication.SelectedIndex = i;
                    break;
                }
            }
        }

        // ── CRUD handlers ─────────────────────────────────────────────────────

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            try
            {
                Interview iv = BuildInterviewFromForm();
                int newId = DatabaseHelper.AddInterview(iv);
                if (newId > 0)
                {
                    MessageBox.Show("Interview (ID: " + newId + ") added successfully.", "Added",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadInterviews();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add failed:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtInterviewId.Text.Trim(), out int id) || id <= 0)
            {
                MessageBox.Show("Enter a valid Interview ID to search.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                Interview iv = DatabaseHelper.FindInterviewById(id);
                if (iv == null)
                {
                    MessageBox.Show("Interview ID " + id + " not found.", "Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                PopulateForm(iv);
                MessageBox.Show("Interview ID " + id + " found.", "Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtInterviewId.Text.Trim(), out int id) || id <= 0)
            {
                MessageBox.Show("Enter a valid Interview ID to update.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInput()) return;
            try
            {
                Interview iv = BuildInterviewFromForm();
                iv.InterviewId = id;
                int rows = DatabaseHelper.UpdateInterview(iv);
                if (rows > 0)
                {
                    MessageBox.Show("Interview ID " + id + " updated successfully.", "Updated",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadInterviews();
                }
                else
                {
                    MessageBox.Show("Interview ID " + id + " not found.", "Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtInterviewId.Text.Trim(), out int id) || id <= 0)
            {
                MessageBox.Show("Enter a valid Interview ID to delete.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete Interview ID " + id + "?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                int rows = DatabaseHelper.DeleteInterview(id);
                if (rows > 0)
                {
                    MessageBox.Show("Interview ID " + id + " deleted successfully.", "Deleted",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadInterviews();
                }
                else
                {
                    MessageBox.Show("Interview ID " + id + " not found.", "Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete failed:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvInterviews_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvInterviews.Rows[e.RowIndex];
            if (row.Cells["InterviewId"].Value == null) return;
            txtInterviewId.Text = row.Cells["InterviewId"].Value.ToString();
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        private bool ValidateInput()
        {
            if (cboApplication.SelectedItem == null)
            {
                MessageBox.Show("Please select a linked application.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private Interview BuildInterviewFromForm()
        {
            ComboItem selected = (ComboItem)cboApplication.SelectedItem;
            DateTime combined = dtpDate.Value.Date.Add(dtpTime.Value.TimeOfDay);

            return new Interview
            {
                ApplicationId = selected.Id,
                InterviewDate = combined,
                InterviewType = cboType.SelectedItem?.ToString() ?? "Phone Screen",
                Notes         = txtNotes.Text.Trim()
            };
        }

        private void PopulateForm(Interview iv)
        {
            txtInterviewId.Text = iv.InterviewId.ToString();
            PreSelectApplication(iv.ApplicationId);
            dtpDate.Value  = iv.InterviewDate.Date;
            dtpTime.Value  = DateTime.Today.Add(iv.InterviewDate.TimeOfDay);
            cboType.Text   = iv.InterviewType;
            txtNotes.Text  = iv.Notes;
        }

        private void ClearFields()
        {
            txtInterviewId.Clear();
            if (cboApplication.Items.Count > 0) cboApplication.SelectedIndex = 0;
            dtpDate.Value    = DateTime.Today;
            dtpTime.Value    = DateTime.Today.AddHours(10);
            cboType.SelectedIndex = 0;
            txtNotes.Clear();
        }

        private void MakeLabel(string text, Point location)
        {
            Label lbl = new Label
            {
                Text     = text,
                Font     = new Font("Arial", 9, FontStyle.Bold),
                Location = location,
                Size     = new Size(200, 20),
                AutoSize = true
            };
            this.Controls.Add(lbl);
        }

        private static Button MakeBtn(string text, Point location, Color color)
        {
            Button b = new Button
            {
                Text      = text,
                Location  = location,
                Size      = new Size(155, 34),
                Font      = new Font("Arial", 9, FontStyle.Bold),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        // ── Helper class for ComboBox items ──────────────────────────────────
        private class ComboItem
        {
            public int    Id      { get; }
            public string Display { get; }

            public ComboItem(int id, string display)
            {
                Id      = id;
                Display = display;
            }

            public override string ToString() { return Display; }
        }
    }
}
