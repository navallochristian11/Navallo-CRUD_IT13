using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace OrderingFoodTransaction_Navallo_IT11_2847
{
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
        }

        private string GetConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            // Set welcome message
            lblWelcome.Text = $"Welcome, {CurrentUser.FullName}!";
            
            // Load all orders
            LoadAllOrders();
            
            // Load food items
            LoadFoodItems();
        }

        private void LoadAllOrders()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnectionString()))
                {
                    string query = @"
                        SELECT o.OrderID, o.CustomerName, f.FoodName, o.Quantity, o.Price, o.Total, 
                               o.OrderDate, o.OrderStatus
                        FROM FoodOrders o
                        LEFT JOIN FoodItems f ON o.FoodID = f.FoodID
                        ORDER BY 
                            CASE 
                                WHEN o.OrderStatus = 'Pending' THEN 1
                                WHEN o.OrderStatus = 'Confirmed' THEN 2
                                WHEN o.OrderStatus = 'Completed' THEN 3
                                WHEN o.OrderStatus = 'Rejected' THEN 4
                                WHEN o.OrderStatus = 'Cancelled' THEN 5
                                ELSE 6
                            END,
                            o.OrderDate DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    
                    // Clear any existing event handlers to prevent duplicates
                    dgvAllOrders.CellFormatting -= new DataGridViewCellFormattingEventHandler(DgvAllOrders_CellFormatting);
                    
                    // Set the data source
                    dgvAllOrders.DataSource = dt;
                    
                    // Format the DataGridView
                    if (dgvAllOrders.Columns.Count > 0)
                    {
                        // Set column headers
                        dgvAllOrders.Columns["OrderID"].HeaderText = "Order ID";
                        dgvAllOrders.Columns["CustomerName"].HeaderText = "Customer Name";
                        dgvAllOrders.Columns["FoodName"].HeaderText = "Food Item";
                        dgvAllOrders.Columns["Quantity"].HeaderText = "Qty";
                        dgvAllOrders.Columns["Price"].HeaderText = "Unit Price";
                        dgvAllOrders.Columns["Total"].HeaderText = "Total Amount";
                        dgvAllOrders.Columns["OrderDate"].HeaderText = "Order Date";
                        dgvAllOrders.Columns["OrderStatus"].HeaderText = "Status";
                        
                        // Format columns
                        dgvAllOrders.Columns["Price"].DefaultCellStyle.Format = "C2";
                        dgvAllOrders.Columns["Total"].DefaultCellStyle.Format = "C2";
                        dgvAllOrders.Columns["OrderDate"].DefaultCellStyle.Format = "MMM dd, yyyy hh:mm tt";
                        
                        // Add the cell formatting event handler
                        dgvAllOrders.CellFormatting += new DataGridViewCellFormattingEventHandler(DgvAllOrders_CellFormatting);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading orders: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void DgvAllOrders_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex >= 0 && dgvAllOrders.Columns[e.ColumnIndex].Name == "OrderStatus" && e.Value != null)
            {
                string status = e.Value.ToString();
                switch (status)
                {
                    case "Pending":
                        e.CellStyle.BackColor = System.Drawing.Color.LightYellow;
                        break;
                    case "Confirmed":
                        e.CellStyle.BackColor = System.Drawing.Color.LightBlue;
                        break;
                    case "Completed":
                        e.CellStyle.BackColor = System.Drawing.Color.LightGreen;
                        break;
                    case "Rejected":
                    case "Cancelled":
                        e.CellStyle.BackColor = System.Drawing.Color.LightPink;
                        break;
                }
            }
        }

        private void LoadFoodItems()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnectionString()))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM FoodItems", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvFoodItems.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading food items: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAllOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAllOrders.Rows[e.RowIndex];
                txtSelectedOrderId.Text = row.Cells["OrderID"].Value.ToString();
                
                // Get current status
                string currentStatus = row.Cells["OrderStatus"].Value.ToString();
                
                // Enable/disable buttons based on current status
                btnConfirmOrder.Enabled = (currentStatus == "Pending");
                btnRejectOrder.Enabled = (currentStatus == "Pending");
                btnCompleteOrder.Enabled = (currentStatus == "Confirmed");
            }
        }

        private void btnConfirmOrder_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSelectedOrderId.Text))
            {
                MessageBox.Show("Please select an order to confirm.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            if (MessageBox.Show("Are you sure you want to confirm this order?", "Confirm Order", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                UpdateOrderStatus("Confirmed");
            }
        }

        private void btnRejectOrder_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSelectedOrderId.Text))
            {
                MessageBox.Show("Please select an order to reject.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            if (MessageBox.Show("Are you sure you want to reject this order?", "Reject Order", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                UpdateOrderStatus("Rejected");
            }
        }

        private void btnCompleteOrder_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSelectedOrderId.Text))
            {
                MessageBox.Show("Please select an order to mark as completed.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            if (MessageBox.Show("Are you sure you want to mark this order as completed?", "Complete Order", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                UpdateOrderStatus("Completed");
            }
        }

        private void UpdateOrderStatus(string newStatus)
        {
            if (string.IsNullOrEmpty(txtSelectedOrderId.Text))
            {
                MessageBox.Show("Please select an order first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int orderId = Convert.ToInt32(txtSelectedOrderId.Text);
            
            try
            {
                using (SqlConnection con = new SqlConnection(GetConnectionString()))
                {
                    con.Open();
                    
                    // First check the current status
                    SqlCommand checkCmd = new SqlCommand("SELECT OrderStatus FROM FoodOrders WHERE OrderID = @id", con);
                    checkCmd.Parameters.AddWithValue("@id", orderId);
                    
                    object result = checkCmd.ExecuteScalar();
                    if (result == null)
                    {
                        MessageBox.Show("Order not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        con.Close();
                        return;
                    }
                    
                    string currentStatus = result.ToString();
                    
                    // Validate status transition
                    bool validTransition = false;
                    string message = "";
                    
                    switch (newStatus)
                    {
                        case "Confirmed":
                            validTransition = (currentStatus == "Pending");
                            message = validTransition ? "Order has been confirmed successfully." : "Only pending orders can be confirmed.";
                            break;
                            
                        case "Rejected":
                            validTransition = (currentStatus == "Pending");
                            message = validTransition ? "Order has been rejected." : "Only pending orders can be rejected.";
                            break;
                            
                        case "Completed":
                            validTransition = (currentStatus == "Confirmed");
                            message = validTransition ? "Order has been completed successfully." : "Only confirmed orders can be marked as completed.";
                            break;
                    }
                    
                    if (!validTransition)
                    {
                        con.Close();
                        MessageBox.Show(message, "Invalid Status Change", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    
                    // Update the order status
                    string updateQuery = "UPDATE FoodOrders SET OrderStatus = @status WHERE OrderID = @id";
                    SqlCommand updateCmd = new SqlCommand(updateQuery, con);
                    updateCmd.Parameters.AddWithValue("@status", newStatus);
                    updateCmd.Parameters.AddWithValue("@id", orderId);
                    
                    int rowsAffected = updateCmd.ExecuteNonQuery();
                    con.Close();
                    
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show(message, "Status Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        // Refresh orders
                        LoadAllOrders();
                        txtSelectedOrderId.Text = "";
                        
                        // Reset button states
                        btnConfirmOrder.Enabled = false;
                        btnRejectOrder.Enabled = false;
                        btnCompleteOrder.Enabled = false;
                    }
                    else
                    {
                        MessageBox.Show("Failed to update order status.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating order status: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddFoodItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFoodName.Text) || !decimal.TryParse(txtFoodPrice.Text, out decimal price))
            {
                MessageBox.Show("Please enter valid food name and price.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(GetConnectionString()))
                {
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO FoodItems (FoodName, Description, Category, Price, IsAvailable) VALUES (@name, @desc, @cat, @price, 1)", con);
                    cmd.Parameters.AddWithValue("@name", txtFoodName.Text.Trim());
                    cmd.Parameters.AddWithValue("@desc", txtFoodDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@cat", cboCategory.Text.Trim());
                    cmd.Parameters.AddWithValue("@price", price);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                    MessageBox.Show("Food item added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Clear fields
                    txtFoodName.Text = "";
                    txtFoodDescription.Text = "";
                    txtFoodPrice.Text = "";
                    cboCategory.SelectedIndex = -1;
                    
                    // Refresh food items
                    LoadFoodItems();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding food item: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvFoodItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvFoodItems.Rows[e.RowIndex];
                txtFoodId.Text = row.Cells["FoodID"].Value.ToString();
                txtFoodName.Text = row.Cells["FoodName"].Value.ToString();
                txtFoodDescription.Text = row.Cells["Description"].Value?.ToString() ?? "";
                cboCategory.Text = row.Cells["Category"].Value?.ToString() ?? "";
                txtFoodPrice.Text = row.Cells["Price"].Value.ToString();
                chkAvailable.Checked = Convert.ToBoolean(row.Cells["IsAvailable"].Value);
            }
        }

        private void btnUpdateFoodItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFoodId.Text))
            {
                MessageBox.Show("Please select a food item to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFoodName.Text) || !decimal.TryParse(txtFoodPrice.Text, out decimal price))
            {
                MessageBox.Show("Please enter valid food name and price.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int foodId = Convert.ToInt32(txtFoodId.Text);

            try
            {
                using (SqlConnection con = new SqlConnection(GetConnectionString()))
                {
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE FoodItems SET FoodName = @name, Description = @desc, Category = @cat, Price = @price, IsAvailable = @avail WHERE FoodID = @id", con);
                    cmd.Parameters.AddWithValue("@name", txtFoodName.Text.Trim());
                    cmd.Parameters.AddWithValue("@desc", txtFoodDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@cat", cboCategory.Text.Trim());
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@avail", chkAvailable.Checked);
                    cmd.Parameters.AddWithValue("@id", foodId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                    MessageBox.Show("Food item updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Clear fields
                    ClearFoodFields();
                    
                    // Refresh food items
                    LoadFoodItems();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating food item: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteFoodItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFoodId.Text))
            {
                MessageBox.Show("Please select a food item to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int foodId = Convert.ToInt32(txtFoodId.Text);

            if (MessageBox.Show("Are you sure you want to delete this food item?", "Confirm Delete", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(GetConnectionString()))
                    {
                        // First check if this food item is used in any orders
                        SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM FoodOrders WHERE FoodID = @id", con);
                        checkCmd.Parameters.AddWithValue("@id", foodId);
                        
                        con.Open();
                        int orderCount = (int)checkCmd.ExecuteScalar();
                        
                        if (orderCount > 0)
                        {
                            MessageBox.Show("This food item cannot be deleted because it is used in existing orders.\n" +
                                "You can mark it as unavailable instead.", "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            con.Close();
                            return;
                        }
                        
                        // If not used in orders, proceed with deletion
                        SqlCommand deleteCmd = new SqlCommand("DELETE FROM FoodItems WHERE FoodID = @id", con);
                        deleteCmd.Parameters.AddWithValue("@id", foodId);
                        deleteCmd.ExecuteNonQuery();
                        con.Close();

                        MessageBox.Show("Food item deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        // Clear fields
                        ClearFoodFields();
                        
                        // Refresh food items
                        LoadFoodItems();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting food item: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearFoodFields()
        {
            txtFoodId.Text = "";
            txtFoodName.Text = "";
            txtFoodDescription.Text = "";
            cboCategory.SelectedIndex = -1;
            txtFoodPrice.Text = "";
            chkAvailable.Checked = true;
        }

        private void btnClearFoodFields_Click(object sender, EventArgs e)
        {
            ClearFoodFields();
        }

        private void btnRefreshOrders_Click(object sender, EventArgs e)
        {
            LoadAllOrders();
            txtSelectedOrderId.Text = "";
            btnConfirmOrder.Enabled = false;
            btnRejectOrder.Enabled = false;
            btnCompleteOrder.Enabled = false;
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
    }
}
