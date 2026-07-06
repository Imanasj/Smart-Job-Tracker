using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SmartJobTracker
{
    /// <summary>
    /// Central ADO.NET helper — all SQL Server interaction goes through here.
    /// Uses parameterized queries throughout to prevent SQL injection.
    /// </summary>
    public static class DatabaseHelper
    {
        // Read connection string from App.config; fall back to LocalDB default.
        private static string _connectionString =
            ConfigurationManager.ConnectionStrings["JobTrackerDb"] != null
                ? ConfigurationManager.ConnectionStrings["JobTrackerDb"].ConnectionString
                : @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=JobTrackerDb;Integrated Security=True;";

        // ── CONNECTION ────────────────────────────────────────────────────────

        public static SqlConnection GetConnection()
        {
            SqlConnection con = new SqlConnection(_connectionString);
            con.Open();
            return con;
        }

        // ── GENERIC HELPERS ───────────────────────────────────────────────────

        /// <summary>Runs INSERT / UPDATE / DELETE. Returns rows affected.</summary>
        public static int ExecuteNonQuery(string sql, Dictionary<string, object> parameters = null)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                AddParameters(cmd, parameters);
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Runs a SELECT and returns a DataTable.</summary>
        public static DataTable ExecuteQuery(string sql, Dictionary<string, object> parameters = null)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                AddParameters(cmd, parameters);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        /// <summary>Runs a SELECT and returns the first column of the first row (scalar).</summary>
        public static object ExecuteScalar(string sql, Dictionary<string, object> parameters = null)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                AddParameters(cmd, parameters);
                return cmd.ExecuteScalar();
            }
        }

        private static void AddParameters(SqlCommand cmd, Dictionary<string, object> parameters)
        {
            if (parameters == null) return;
            foreach (KeyValuePair<string, object> kv in parameters)
                cmd.Parameters.AddWithValue(kv.Key, kv.Value ?? DBNull.Value);
        }

        // ── DATABASE SETUP ────────────────────────────────────────────────────

        /// <summary>
        /// Creates the JobTrackerDb database and all tables if they do not already exist.
        /// Call once at application startup.
        /// </summary>
        public static bool InitializeDatabase()
        {
            try
            {
                // First connect to master to create the database if needed
                string masterCs = _connectionString
                    .Replace("Initial Catalog=JobTrackerDb", "Initial Catalog=master")
                    .Replace("Database=JobTrackerDb", "Database=master");

                using (SqlConnection con = new SqlConnection(masterCs))
                {
                    con.Open();
                    string createDb =
                        "IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'JobTrackerDb') " +
                        "CREATE DATABASE JobTrackerDb;";
                    using (SqlCommand cmd = new SqlCommand(createDb, con))
                        cmd.ExecuteNonQuery();
                }

                // Now connect to JobTrackerDb and create tables
                using (SqlConnection con = GetConnection())
                {
                    // Roles table (NEW in Deliverable III) — lookup table, 1:M Roles -> Users
                    string createRoles =
                        "IF NOT EXISTS (SELECT * FROM sys.tables WHERE name='Roles') " +
                        "CREATE TABLE Roles (" +
                        "  RoleId   INT IDENTITY(1,1) PRIMARY KEY," +
                        "  RoleName NVARCHAR(20) NOT NULL UNIQUE" +
                        ");";

                    // Users table (RoleId added in Deliverable III)
                    string createUsers =
                        "IF NOT EXISTS (SELECT * FROM sys.tables WHERE name='Users') " +
                        "CREATE TABLE Users (" +
                        "  UserId       INT IDENTITY(1,1) PRIMARY KEY," +
                        "  FullName     NVARCHAR(100) NOT NULL," +
                        "  Email        NVARCHAR(150) NOT NULL UNIQUE," +
                        "  PasswordHash NVARCHAR(256) NOT NULL," +
                        "  RoleId       INT NOT NULL DEFAULT 2 REFERENCES Roles(RoleId)" +
                        ");";

                    // Applications table
                    string createApps =
                        "IF NOT EXISTS (SELECT * FROM sys.tables WHERE name='Applications') " +
                        "CREATE TABLE Applications (" +
                        "  ApplicationId INT IDENTITY(1,1) PRIMARY KEY," +
                        "  CompanyName   NVARCHAR(100) NOT NULL," +
                        "  JobTitle      NVARCHAR(100) NOT NULL," +
                        "  DateApplied   DATE          NOT NULL," +
                        "  Status        NVARCHAR(50)  NOT NULL DEFAULT 'Applied'," +
                        "  Notes         NVARCHAR(500)     NULL," +
                        "  UserId        INT           NOT NULL REFERENCES Users(UserId)" +
                        ");";

                    // Interviews table (NEW in Deliverable II)
                    string createInterviews =
                        "IF NOT EXISTS (SELECT * FROM sys.tables WHERE name='Interviews') " +
                        "CREATE TABLE Interviews (" +
                        "  InterviewId    INT IDENTITY(1,1) PRIMARY KEY," +
                        "  ApplicationId  INT           NOT NULL REFERENCES Applications(ApplicationId)," +
                        "  InterviewDate  DATETIME      NOT NULL," +
                        "  InterviewType  NVARCHAR(50)  NOT NULL," +
                        "  Notes          NVARCHAR(500)     NULL" +
                        ");";

                    using (SqlCommand cmd = new SqlCommand(createRoles, con))
                        cmd.ExecuteNonQuery();
                    using (SqlCommand cmd = new SqlCommand(createUsers, con))
                        cmd.ExecuteNonQuery();
                    using (SqlCommand cmd = new SqlCommand(createApps, con))
                        cmd.ExecuteNonQuery();
                    using (SqlCommand cmd = new SqlCommand(createInterviews, con))
                        cmd.ExecuteNonQuery();

                    // ── Migration (NEW): upgrade a Users table that already existed
                    // from Deliverable II, which has no RoleId column yet.
                    string migrateUsersRoleId =
                        "IF NOT EXISTS (SELECT * FROM sys.columns " +
                        "  WHERE object_id = OBJECT_ID('Users') AND name = 'RoleId') " +
                        "ALTER TABLE Users ADD RoleId INT NOT NULL DEFAULT 2;";
                    using (SqlCommand cmd = new SqlCommand(migrateUsersRoleId, con))
                        cmd.ExecuteNonQuery();

                    // Seed default roles (Admin = 1, User = 2) — must happen before
                    // the FK constraint below, since RoleId=2 must already exist in Roles.
                    string seedRoles =
                        "IF NOT EXISTS (SELECT * FROM Roles WHERE RoleName='Admin') " +
                        "INSERT INTO Roles (RoleName) VALUES ('Admin');" +
                        "IF NOT EXISTS (SELECT * FROM Roles WHERE RoleName='User') " +
                        "INSERT INTO Roles (RoleName) VALUES ('User');";
                    using (SqlCommand cmd = new SqlCommand(seedRoles, con))
                        cmd.ExecuteNonQuery();

                    // Add the FK constraint separately (can't be added inline once the
                    // column already has data, but DEFAULT 2 means every existing row
                    // already satisfies it now that Roles is seeded).
                    string addRoleFk =
                        "IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Users_Roles') " +
                        "ALTER TABLE Users ADD CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES Roles(RoleId);";
                    using (SqlCommand cmd = new SqlCommand(addRoleFk, con))
                        cmd.ExecuteNonQuery();

                    // Seed one default Admin account so the login module can be demoed
                    // out of the box. Login: admin@jobtracker.com / admin123
                    string seedAdmin =
                        "IF NOT EXISTS (SELECT * FROM Users WHERE Email='admin@jobtracker.com') " +
                        "INSERT INTO Users (FullName, Email, PasswordHash, RoleId) " +
                        "SELECT 'System Administrator', 'admin@jobtracker.com', 'admin123', RoleId " +
                        "FROM Roles WHERE RoleName='Admin';";
                    using (SqlCommand cmd = new SqlCommand(seedAdmin, con))
                        cmd.ExecuteNonQuery();
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database initialization failed:\n\n" + ex.Message +
                    "\n\nMake sure SQL Server LocalDB is installed.\n" +
                    "Install via: Visual Studio Installer → Individual Components → SQL Server Express LocalDB",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // ── USER CRUD ─────────────────────────────────────────────────────────

        /// <summary>INSERT a new user with the default "User" role. Returns the new UserId or -1 on failure.</summary>
        public static int AddUser(string fullName, string email, string passwordHash)
        {
            string sql =
                "INSERT INTO Users (FullName, Email, PasswordHash, RoleId) " +
                "OUTPUT INSERTED.UserId " +
                "SELECT @name, @email, @pwd, RoleId FROM Roles WHERE RoleName='User';";
            object result = ExecuteScalar(sql, new Dictionary<string, object>
            {
                { "@name",  fullName },
                { "@email", email },
                { "@pwd",   passwordHash }
            });
            return result != null ? Convert.ToInt32(result) : -1;
        }

        /// <summary>Finds a user by email (joined with Roles). Returns null if not found.</summary>
        public static User FindUserByEmail(string email)
        {
            string sql =
                "SELECT u.UserId, u.FullName, u.Email, u.PasswordHash, u.RoleId, r.RoleName " +
                "FROM Users u INNER JOIN Roles r ON u.RoleId = r.RoleId " +
                "WHERE u.Email = @email;";
            DataTable dt = ExecuteQuery(sql, new Dictionary<string, object> { { "@email", email } });
            if (dt.Rows.Count == 0) return null;
            DataRow r = dt.Rows[0];
            return new User(
                Convert.ToInt32(r["UserId"]),
                r["FullName"].ToString(),
                r["Email"].ToString(),
                r["PasswordHash"].ToString(),
                Convert.ToInt32(r["RoleId"]),
                r["RoleName"].ToString()
            );
        }

        /// <summary>Returns true if an account already exists with this email.</summary>
        public static bool EmailExists(string email)
        {
            string sql = "SELECT COUNT(*) FROM Users WHERE Email = @email;";
            object result = ExecuteScalar(sql, new Dictionary<string, object> { { "@email", email } });
            return Convert.ToInt32(result) > 0;
        }

        // ── APPLICATION CRUD ──────────────────────────────────────────────────

        /// <summary>INSERT a new application. Returns the new ApplicationId.</summary>
        public static int AddApplication(JobApplication app)
        {
            string sql =
                "INSERT INTO Applications (CompanyName, JobTitle, DateApplied, Status, Notes, UserId) " +
                "OUTPUT INSERTED.ApplicationId " +
                "VALUES (@co, @jt, @da, @st, @no, @uid);";
            object result = ExecuteScalar(sql, new Dictionary<string, object>
            {
                { "@co",  app.CompanyName },
                { "@jt",  app.JobTitle },
                { "@da",  app.DateApplied.Date },
                { "@st",  app.Status },
                { "@no",  string.IsNullOrWhiteSpace(app.Notes) ? (object)DBNull.Value : app.Notes },
                { "@uid", app.UserId }
            });
            return result != null ? Convert.ToInt32(result) : -1;
        }

        /// <summary>SELECT all applications for a given user, with optional keyword filter.</summary>
        public static DataTable GetApplications(int userId, string keyword = "", string statusFilter = "")
        {
            string sql =
                "SELECT ApplicationId, CompanyName, JobTitle, DateApplied, Status, Notes " +
                "FROM Applications " +
                "WHERE UserId = @uid";

            Dictionary<string, object> p = new Dictionary<string, object> { { "@uid", userId } };

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                sql += " AND (CompanyName LIKE @kw OR JobTitle LIKE @kw OR Notes LIKE @kw)";
                p["@kw"] = "%" + keyword.Trim() + "%";
            }

            if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "All")
            {
                sql += " AND Status = @st";
                p["@st"] = statusFilter;
            }

            sql += " ORDER BY DateApplied DESC;";
            return ExecuteQuery(sql, p);
        }

        /// <summary>UPDATE an existing application record.</summary>
        public static int UpdateApplication(JobApplication app)
        {
            string sql =
                "UPDATE Applications SET " +
                "  CompanyName = @co, JobTitle = @jt, DateApplied = @da, " +
                "  Status = @st, Notes = @no " +
                "WHERE ApplicationId = @id;";
            return ExecuteNonQuery(sql, new Dictionary<string, object>
            {
                { "@co",  app.CompanyName },
                { "@jt",  app.JobTitle },
                { "@da",  app.DateApplied.Date },
                { "@st",  app.Status },
                { "@no",  string.IsNullOrWhiteSpace(app.Notes) ? (object)DBNull.Value : app.Notes },
                { "@id",  app.ApplicationId }
            });
        }

        /// <summary>DELETE an application and its linked interviews.</summary>
        public static int DeleteApplication(int applicationId)
        {
            // Delete child interviews first (foreign key)
            ExecuteNonQuery("DELETE FROM Interviews WHERE ApplicationId = @id;",
                new Dictionary<string, object> { { "@id", applicationId } });

            return ExecuteNonQuery("DELETE FROM Applications WHERE ApplicationId = @id;",
                new Dictionary<string, object> { { "@id", applicationId } });
        }

        /// <summary>SELECT a single application by ID.</summary>
        public static JobApplication FindApplicationById(int applicationId)
        {
            string sql =
                "SELECT ApplicationId, CompanyName, JobTitle, DateApplied, Status, Notes, UserId " +
                "FROM Applications WHERE ApplicationId = @id;";
            DataTable dt = ExecuteQuery(sql, new Dictionary<string, object> { { "@id", applicationId } });
            if (dt.Rows.Count == 0) return null;
            DataRow r = dt.Rows[0];
            return new JobApplication
            {
                ApplicationId = Convert.ToInt32(r["ApplicationId"]),
                CompanyName   = r["CompanyName"].ToString(),
                JobTitle      = r["JobTitle"].ToString(),
                DateApplied   = Convert.ToDateTime(r["DateApplied"]),
                Status        = r["Status"].ToString(),
                Notes         = r["Notes"] == DBNull.Value ? "" : r["Notes"].ToString(),
                UserId        = Convert.ToInt32(r["UserId"])
            };
        }

        // ── INTERVIEW CRUD ────────────────────────────────────────────────────

        /// <summary>INSERT a new interview. Returns the new InterviewId.</summary>
        public static int AddInterview(Interview iv)
        {
            string sql =
                "INSERT INTO Interviews (ApplicationId, InterviewDate, InterviewType, Notes) " +
                "OUTPUT INSERTED.InterviewId " +
                "VALUES (@appId, @date, @type, @notes);";
            object result = ExecuteScalar(sql, new Dictionary<string, object>
            {
                { "@appId", iv.ApplicationId },
                { "@date",  iv.InterviewDate },
                { "@type",  iv.InterviewType },
                { "@notes", string.IsNullOrWhiteSpace(iv.Notes) ? (object)DBNull.Value : iv.Notes }
            });
            return result != null ? Convert.ToInt32(result) : -1;
        }

        /// <summary>SELECT all interviews for a given user (joined with Applications).</summary>
        public static DataTable GetInterviews(int userId)
        {
            string sql =
                "SELECT i.InterviewId, i.ApplicationId, a.CompanyName, a.JobTitle, " +
                "       i.InterviewDate, i.InterviewType, i.Notes " +
                "FROM Interviews i " +
                "INNER JOIN Applications a ON i.ApplicationId = a.ApplicationId " +
                "WHERE a.UserId = @uid " +
                "ORDER BY i.InterviewDate DESC;";
            return ExecuteQuery(sql, new Dictionary<string, object> { { "@uid", userId } });
        }

        /// <summary>SELECT a single interview by ID (with company/job info).</summary>
        public static Interview FindInterviewById(int interviewId)
        {
            string sql =
                "SELECT i.InterviewId, i.ApplicationId, a.CompanyName, a.JobTitle, " +
                "       i.InterviewDate, i.InterviewType, i.Notes " +
                "FROM Interviews i " +
                "INNER JOIN Applications a ON i.ApplicationId = a.ApplicationId " +
                "WHERE i.InterviewId = @id;";
            DataTable dt = ExecuteQuery(sql, new Dictionary<string, object> { { "@id", interviewId } });
            if (dt.Rows.Count == 0) return null;
            DataRow r = dt.Rows[0];
            return new Interview
            {
                InterviewId   = Convert.ToInt32(r["InterviewId"]),
                ApplicationId = Convert.ToInt32(r["ApplicationId"]),
                CompanyName   = r["CompanyName"].ToString(),
                JobTitle      = r["JobTitle"].ToString(),
                InterviewDate = Convert.ToDateTime(r["InterviewDate"]),
                InterviewType = r["InterviewType"].ToString(),
                Notes         = r["Notes"] == DBNull.Value ? "" : r["Notes"].ToString()
            };
        }

        /// <summary>UPDATE an existing interview record.</summary>
        public static int UpdateInterview(Interview iv)
        {
            string sql =
                "UPDATE Interviews SET " +
                "  ApplicationId = @appId, InterviewDate = @date, " +
                "  InterviewType = @type, Notes = @notes " +
                "WHERE InterviewId = @id;";
            return ExecuteNonQuery(sql, new Dictionary<string, object>
            {
                { "@appId", iv.ApplicationId },
                { "@date",  iv.InterviewDate },
                { "@type",  iv.InterviewType },
                { "@notes", string.IsNullOrWhiteSpace(iv.Notes) ? (object)DBNull.Value : iv.Notes },
                { "@id",    iv.InterviewId }
            });
        }

        /// <summary>DELETE an interview by ID.</summary>
        public static int DeleteInterview(int interviewId)
        {
            return ExecuteNonQuery("DELETE FROM Interviews WHERE InterviewId = @id;",
                new Dictionary<string, object> { { "@id", interviewId } });
        }

        // ── SUMMARY / REPORT QUERIES ──────────────────────────────────────────

        /// <summary>Returns counts grouped by Status for the current user.</summary>
        public static DataTable GetStatusSummary(int userId)
        {
            string sql =
                "SELECT Status, COUNT(*) AS Total " +
                "FROM Applications WHERE UserId = @uid " +
                "GROUP BY Status ORDER BY Total DESC;";
            return ExecuteQuery(sql, new Dictionary<string, object> { { "@uid", userId } });
        }

        /// <summary>
        /// Exception Report (NEW in Deliverable III): applications still sitting in
        /// "Applied" status more than 14 days after the apply date, with no interview
        /// on file — these need follow-up.
        /// </summary>
        public static DataTable GetExceptionReport(int userId)
        {
            string sql =
                "SELECT a.ApplicationId, a.CompanyName, a.JobTitle, a.DateApplied, a.Status, " +
                "       DATEDIFF(DAY, a.DateApplied, GETDATE()) AS DaysSinceApplied " +
                "FROM Applications a " +
                "WHERE a.UserId = @uid AND a.Status = 'Applied' " +
                "  AND DATEDIFF(DAY, a.DateApplied, GETDATE()) > 14 " +
                "  AND NOT EXISTS (SELECT 1 FROM Interviews i WHERE i.ApplicationId = a.ApplicationId) " +
                "ORDER BY DaysSinceApplied DESC;";
            return ExecuteQuery(sql, new Dictionary<string, object> { { "@uid", userId } });
        }

        /// <summary>
        /// Upcoming Interviews report (NEW in Deliverable III): interviews scheduled
        /// in the next 7 days for the current user.
        /// </summary>
        public static DataTable GetUpcomingInterviews(int userId)
        {
            string sql =
                "SELECT i.InterviewId, a.CompanyName, a.JobTitle, i.InterviewDate, i.InterviewType " +
                "FROM Interviews i " +
                "INNER JOIN Applications a ON i.ApplicationId = a.ApplicationId " +
                "WHERE a.UserId = @uid " +
                "  AND i.InterviewDate BETWEEN GETDATE() AND DATEADD(DAY, 7, GETDATE()) " +
                "ORDER BY i.InterviewDate ASC;";
            return ExecuteQuery(sql, new Dictionary<string, object> { { "@uid", userId } });
        }

        // ── ADMIN QUERIES (NEW in Deliverable III) ────────────────────────────

        /// <summary>Admin: lists every registered user with their role and how many applications they have logged.</summary>
        public static DataTable GetAllUsersForAdmin()
        {
            string sql =
                "SELECT u.UserId, u.FullName, u.Email, r.RoleName, " +
                "       (SELECT COUNT(*) FROM Applications ap WHERE ap.UserId = u.UserId) AS TotalApplications " +
                "FROM Users u INNER JOIN Roles r ON u.RoleId = r.RoleId " +
                "ORDER BY u.FullName;";
            return ExecuteQuery(sql);
        }

        /// <summary>Admin: system-wide summary report — application count by status, across all users.</summary>
        public static DataTable GetSystemWideStatusSummary()
        {
            string sql =
                "SELECT Status, COUNT(*) AS Total FROM Applications " +
                "GROUP BY Status ORDER BY Total DESC;";
            return ExecuteQuery(sql);
        }

        /// <summary>Admin: every application in the system with the owning user's name (JOIN).</summary>
        public static DataTable GetAllApplicationsForAdmin()
        {
            string sql =
                "SELECT a.ApplicationId, u.FullName AS Owner, a.CompanyName, a.JobTitle, " +
                "       a.DateApplied, a.Status " +
                "FROM Applications a INNER JOIN Users u ON a.UserId = u.UserId " +
                "ORDER BY a.DateApplied DESC;";
            return ExecuteQuery(sql);
        }
    }
}
