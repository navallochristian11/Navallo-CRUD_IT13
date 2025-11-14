using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace OrderingFoodTransaction_Navallo_IT11_2847
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private string GetConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            // Center the form on screen
            this.CenterToScreen();
            
            // Set focus to first field
            txtFullName.Focus();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Validate input fields
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                MessageBox.Show("Please fill in all required fields.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(GetConnectionString()))
                {
                    // Check if username already exists
                    SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Username = @username", con);
                    checkCmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                    
                    con.Open();
                    int userCount = (int)checkCmd.ExecuteScalar();
                    
                    if (userCount > 0)
                    {
                        MessageBox.Show("Username already exists. Please choose a different username.", 
                            "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtUsername.Focus();
                        con.Close();
                        return;
                    }

                    // Insert new user
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Users (Username, Password, FullName, UserType, Email, Phone, CreatedDate) " +
                        "VALUES (@username, @password, @fullname, 'Customer', @email, @phone, GETDATE())", con);
                    
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim());
                    cmd.Parameters.AddWithValue("@fullname", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                    
                    cmd.ExecuteNonQuery();
                    con.Close();

                    MessageBox.Show("Registration successful! You can now log in with your new account.", 
                        "Registration Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Return to login form
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during registration: " + ex.Message, 
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
