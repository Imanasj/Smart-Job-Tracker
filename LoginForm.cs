using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartJobTracker
{
    public class LoginForm : Form
    {
        // ── Controls ─────────────────────────────────────────────────────────
        private Label   lblTitle;
        private Label   lblEmail;
        private TextBox txtEmail;
        private Label   lblPassword;
        private TextBox txtPassword;
        private Button  btnLogin;
        private Button  btnShowRegister;

        private Panel   pnlRegister;
        private Label   lblRegTitle;
        private Label   lblFullName;
        private TextBox txtFullName;
        private Label   lblRegEmail;
        private TextBox txtRegEmail;
        private Label   lblRegPassword;
        private TextBox txtRegPassword;
        private Label   lblConfirmPwd;
        private TextBox txtConfirmPwd;
        private Button  btnCreateAccount;
        private Button  btnBackToLogin;

        public LoginForm()
        {
            // Initialize database (creates tables if first run)
            if (!DatabaseHelper.InitializeDatabase())
            {
                // DB failed — app can still open but login will fail gracefully
            }
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text            = "Smart Job Tracker — Login";
            this.Size            = new Size(460, 520);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.BackColor       = Color.FromArgb(245, 248, 252);
            this.FormClosed     += (s, e) => Application.Exit();

            // Title
            lblTitle = new Label
            {
                Text      = "Smart Job Tracker",
                Font      = new Font("Arial", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 56, 100),
                Location  = new Point(60, 40),
                Size      = new Size(320, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };
            var lblSub = new Label
            {
                Text      = "Organize your job search in one place",
                Font      = new Font("Arial", 9),
                ForeColor = Color.Gray,
                Location  = new Point(60, 82),
                Size      = new Size(320, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Email
            lblEmail = MakeLabel("Email Address", new Point(60, 140));
            txtEmail = MakeTextBox(new Point(60, 162));

            // Password
            lblPassword = MakeLabel("Password", new Point(60, 205));
            txtPassword = MakeTextBox(new Point(60, 227));
            txtPassword.PasswordChar = '*';

            // Login button
            btnLogin = MakeButton("Log In", new Point(60, 285), Color.FromArgb(31, 56, 100));
            btnLogin.Click += btnLogin_Click;

            var lblOr = new Label
            {
                Text      = "— or —",
                Font      = new Font("Arial", 9),
                ForeColor = Color.Gray,
                Location  = new Point(60, 338),
                Size      = new Size(320, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            btnShowRegister = new Button
            {
                Text      = "Create a New Account",
                Location  = new Point(60, 365),
                Size      = new Size(320, 36),
                Font      = new Font("Arial", 10),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(46, 95, 163),
                FlatStyle = FlatStyle.Flat
            };
            btnShowRegister.FlatAppearance.BorderColor = Color.FromArgb(46, 95, 163);
            btnShowRegister.Click += (s, e) => { pnlRegister.Visible = true; pnlRegister.BringToFront(); };

            // ── Register panel ────────────────────────────────────────────────
            pnlRegister = new Panel
            {
                Location  = new Point(0, 0),
                Size      = new Size(460, 520),
                BackColor = Color.FromArgb(245, 248, 252),
                Visible   = false
            };

            lblRegTitle = new Label
            {
                Text      = "Create Your Account",
                Font      = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 56, 100),
                Location  = new Point(60, 30),
                Size      = new Size(320, 36),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblFullName     = MakeLabel("Full Name",                    new Point(60, 85));
            txtFullName     = MakeTextBox(new Point(60, 107));
            lblRegEmail     = MakeLabel("Email Address",                new Point(60, 148));
            txtRegEmail     = MakeTextBox(new Point(60, 170));
            lblRegPassword  = MakeLabel("Password (min 6 characters)",  new Point(60, 211));
            txtRegPassword  = MakeTextBox(new Point(60, 233));
            txtRegPassword.PasswordChar  = '*';
            lblConfirmPwd   = MakeLabel("Confirm Password",             new Point(60, 274));
            txtConfirmPwd   = MakeTextBox(new Point(60, 296));
            txtConfirmPwd.PasswordChar   = '*';

            btnCreateAccount = MakeButton("Create Account", new Point(60, 348), Color.FromArgb(31, 56, 100));
            btnCreateAccount.Click += btnCreateAccount_Click;

            btnBackToLogin = new Button
            {
                Text      = "Back to Login",
                Location  = new Point(60, 400),
                Size      = new Size(320, 30),
                Font      = new Font("Arial", 9),
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(46, 95, 163),
                FlatStyle = FlatStyle.Flat
            };
            btnBackToLogin.FlatAppearance.BorderSize = 0;
            btnBackToLogin.Click += (s, e) => pnlRegister.Visible = false;

            pnlRegister.Controls.AddRange(new Control[] {
                lblRegTitle,
                lblFullName, txtFullName,
                lblRegEmail, txtRegEmail,
                lblRegPassword, txtRegPassword,
                lblConfirmPwd, txtConfirmPwd,
                btnCreateAccount, btnBackToLogin
            });

            this.Controls.AddRange(new Control[] {
                lblTitle, lblSub,
                lblEmail, txtEmail,
                lblPassword, txtPassword,
                btnLogin, lblOr, btnShowRegister,
                pnlRegister
            });
        }

        // ── Event Handlers ────────────────────────────────────────────────────

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string pwd   = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(pwd))
            {
                MessageBox.Show("Please enter your email and password.", "Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                User found = DatabaseHelper.FindUserByEmail(email);

                if (found == null || found.PasswordHash != pwd)
                {
                    MessageBox.Show("Invalid email or password.", "Login Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    return;
                }

                DashboardForm dash;
                if (found.IsAdmin())
                {
                    AdminDashboardForm adminDash = new AdminDashboardForm(found);
                    adminDash.Show();
                    this.Hide();
                    return;
                }

                dash = new DashboardForm(found);
                dash.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login error:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            string name  = txtFullName.Text.Trim();
            string email = txtRegEmail.Text.Trim();
            string pwd   = txtRegPassword.Text;
            string conf  = txtConfirmPwd.Text;

            if (string.IsNullOrWhiteSpace(name))
            { MessageBox.Show("Full Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!email.Contains("@"))
            { MessageBox.Show("Please enter a valid email address.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (pwd.Length < 6)
            { MessageBox.Show("Password must be at least 6 characters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (pwd != conf)
            { MessageBox.Show("Passwords do not match.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            try
            {
                if (DatabaseHelper.EmailExists(email))
                {
                    MessageBox.Show("An account with this email already exists.", "Registration Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int newId = DatabaseHelper.AddUser(name, email, pwd);
                if (newId > 0)
                {
                    MessageBox.Show("Account created! Welcome, " + name + ".\n\nYou can now log in.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtEmail.Text = email;
                    txtPassword.Clear();
                    pnlRegister.Visible = false;
                }
                else
                {
                    MessageBox.Show("Failed to create account. Please try again.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Registration error:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        private static Label MakeLabel(string text, Point location)
        {
            return new Label
            {
                Text     = text,
                Font     = new Font("Arial", 9, FontStyle.Bold),
                Location = location,
                Size     = new Size(320, 20)
            };
        }

        private static TextBox MakeTextBox(Point location)
        {
            return new TextBox
            {
                Location = location,
                Size     = new Size(320, 28),
                Font     = new Font("Arial", 10)
            };
        }

        private static Button MakeButton(string text, Point location, Color backColor)
        {
            Button b = new Button
            {
                Text      = text,
                Location  = location,
                Size      = new Size(320, 38),
                Font      = new Font("Arial", 11, FontStyle.Bold),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }
    }
}
