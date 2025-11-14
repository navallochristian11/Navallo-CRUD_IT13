using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace OrderingFoodTransaction_Navallo_IT11_2847
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private string GetConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(GetConnectionString()))
                {
                    SqlCommand cmd = new SqlCommand("SELECT * FROM Users WHERE Username = @username AND Password = @password", con);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        int userId = Convert.ToInt32(reader["UserID"]);
                        string userType = reader["UserType"].ToString();
                        string fullName = reader["FullName"].ToString();

                        // Store user info in a static class for use across the application
                        CurrentUser.UserID = userId;
                        CurrentUser.Username = username;
                        CurrentUser.FullName = fullName;
                        CurrentUser.UserType = userType;

                        reader.Close();
                        con.Close();

                        this.Hide();

                        if (userType.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                        {
                            AdminDashboard adminForm = new AdminDashboard();
                            adminForm.FormClosed += (s, args) => this.Close();
                            adminForm.Show();
                        }
                        else
                        {
                            CustomerDashboard custForm = new CustomerDashboard();
                            custForm.FormClosed += (s, args) => this.Close();
                            custForm.Show();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Center the form on screen
            this.CenterToScreen();
            
            // Set focus to username textbox
            txtUsername.Focus();
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Open the registration form
            RegisterForm registerForm = new RegisterForm();
            this.Hide();
            if (registerForm.ShowDialog() == DialogResult.OK)
            {
                // If registration was successful, show a message
                MessageBox.Show("Registration successful! Please log in with your new account.", 
                    "Registration Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            this.Show();
            txtUsername.Focus();
        }
    }

    // Static class to store current user information
    public static class CurrentUser
    {
        public static int UserID { get; set; }
        public static string Username { get; set; }
        public static string FullName { get; set; }
        public static string UserType { get; set; }
    }
}
