using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace OrderingFoodTransaction_Navallo_IT11_2847
{
    public partial class CustomerDashboard : Form
    {
        public CustomerDashboard()
        {
            InitializeComponent();
        }

        private string GetConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        }

        private void CustomerDashboard_Load(object sender, EventArgs e)
        {
            // Set welcome message
            lblWelcome.Text = $"Welcome, {CurrentUser.FullName}!";
            
            // Load food items into dropdown
            LoadFoodItems();
            
            // Load customer's orders
            LoadCustomerOrders();
        }

        private void LoadFoodItems()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnectionString()))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT FoodID, FoodName, Price, Description FROM FoodItems WHERE IsAvailable = 1", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Set up the combo box
                    cboFoodItems.DataSource = dt;
                    cboFoodItems.DisplayMember = "FoodName";
                    cboFoodItems.ValueMember = "FoodID";

                    // Also populate the DataGridView for menu display
                    dgvMenu.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading food items: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCustomerOrders()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnectionString()))
                {
                    string query = @"
                        SELECT o.OrderID, f.FoodName, o.Quantity, o.Price, o.Total, o.OrderDate, o.OrderStatus
                        FROM FoodOrders o
                        INNER JOIN FoodItems f ON o.FoodID = f.FoodID
                        WHERE o.UserID = @userId
                        ORDER BY o.OrderDate DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.SelectCommand.Parameters.AddWithValue("@userId", CurrentUser.UserID);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvMyOrders.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading orders: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboFoodItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboFoodItems.SelectedIndex != -1)
            {
                DataRowView drv = (DataRowView)cboFoodItems.SelectedItem;
                decimal price = Convert.ToDecimal(drv["Price"]);
                txtPrice.Text = price.ToString("0.00");
                txtDescription.Text = drv["Description"].ToString();
            }
        }

        private void nudQuantity_ValueChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        private void CalculateTotal()
        {
            if (!string.IsNullOrEmpty(txtPrice.Text) && decimal.TryParse(txtPrice.Text, out decimal price))
            {
                int quantity = (int)nudQuantity.Value;
                decimal total = price * quantity;
                txtTotal.Text = total.ToString("0.00");
            }
        }

        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (cboFoodItems.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a food item.", "Order Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (nudQuantity.Value <= 0)
            {
                MessageBox.Show("Quantity must be greater than zero.", "Order Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int foodId = Convert.ToInt32(cboFoodItems.SelectedValue);
                int quantity = (int)nudQuantity.Value;
                decimal price = Convert.ToDecimal(txtPrice.Text);
                decimal total = Convert.ToDecimal(txtTotal.Text);

                using (SqlConnection con = new SqlConnection(GetConnectionString()))
                {
                    string query = @"
                        INSERT INTO FoodOrders (UserID, FoodID, CustomerName, FoodName, Quantity, Price, OrderDate, OrderStatus)
                        VALUES (@userId, @foodId, @customerName, @foodName, @quantity, @price, GETDATE(), 'Pending')";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@userId", CurrentUser.UserID);
                    cmd.Parameters.AddWithValue("@foodId", foodId);
                    cmd.Parameters.AddWithValue("@customerName", CurrentUser.FullName);
                    cmd.Parameters.AddWithValue("@foodName", cboFoodItems.Text);
                    cmd.Parameters.AddWithValue("@quantity", quantity);
                    cmd.Parameters.AddWithValue("@price", price);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                    MessageBox.Show("Your order has been placed successfully!", "Order Confirmation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Reset form
                    nudQuantity.Value = 1;
                    
                    // Refresh orders
                    LoadCustomerOrders();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error placing order: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvMyOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMyOrders.Rows[e.RowIndex];
                txtSelectedOrderId.Text = row.Cells["OrderID"].Value.ToString();
                
                // Enable or disable cancel button based on order status
                string status = row.Cells["OrderStatus"].Value.ToString();
                btnCancelOrder.Enabled = (status == "Pending");
            }
        }

        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSelectedOrderId.Text))
            {
                MessageBox.Show("Please select an order to cancel.", "Cancel Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int orderId = Convert.ToInt32(txtSelectedOrderId.Text);

            // Confirm cancellation
            if (MessageBox.Show("Are you sure you want to cancel this order?", "Confirm Cancellation", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(GetConnectionString()))
                    {
                        // First check if the order is still in Pending status
                        SqlCommand checkCmd = new SqlCommand(
                            "SELECT OrderStatus FROM FoodOrders WHERE OrderID = @orderId AND UserID = @userId", con);
                        checkCmd.Parameters.AddWithValue("@orderId", orderId);
                        checkCmd.Parameters.AddWithValue("@userId", CurrentUser.UserID);

                        con.Open();
                        string status = (string)checkCmd.ExecuteScalar();

                        if (status != "Pending")
                        {
                            MessageBox.Show("Sorry, you can only cancel orders with 'Pending' status.", 
                                "Cancel Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            con.Close();
                            return;
                        }

                        // If status is Pending, proceed with cancellation
                        SqlCommand cancelCmd = new SqlCommand(
                            "UPDATE FoodOrders SET OrderStatus = 'Cancelled' WHERE OrderID = @orderId AND UserID = @userId", con);
                        cancelCmd.Parameters.AddWithValue("@orderId", orderId);
                        cancelCmd.Parameters.AddWithValue("@userId", CurrentUser.UserID);
                        
                        cancelCmd.ExecuteNonQuery();
                        con.Close();

                        MessageBox.Show("Order has been cancelled successfully.", 
                            "Order Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        // Refresh orders
                        LoadCustomerOrders();
                        txtSelectedOrderId.Text = "";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error cancelling order: " + ex.Message, 
                        "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Hide();
                LoginForm loginForm = new LoginForm();
                loginForm.FormClosed += (s, args) => this.Close();
                loginForm.Show();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCustomerOrders();
        }
    }
}
