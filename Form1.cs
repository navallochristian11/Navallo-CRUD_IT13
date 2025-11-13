using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Windows.Forms;

namespace OrderingFoodTransaction_Navallo_IT11_2847
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private string GetConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            using (SqlConnection con = new SqlConnection(GetConnectionString()))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM FoodOrders ORDER BY OrderID DESC", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvOrders.DataSource = dt;
            }
        }

        private void ClearFields()
        {
            txtOrderID.Text = "";
            txtCustomerName.Text = "";
            txtFoodName.Text = "";
            txtQuantity.Text = "";
            txtPrice.Text = "";
            txtSearch.Text = "";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text) ||
                string.IsNullOrWhiteSpace(txtFoodName.Text) ||
                !int.TryParse(txtQuantity.Text, out int qty) ||
                !decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Please enter valid details.");
                return;
            }

            using (SqlConnection con = new SqlConnection(GetConnectionString()))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO FoodOrders (CustomerName, FoodName, Quantity, Price) VALUES (@cust, @food, @qty, @price)", con);
                cmd.Parameters.AddWithValue("@cust", txtCustomerName.Text.Trim());
                cmd.Parameters.AddWithValue("@food", txtFoodName.Text.Trim());
                cmd.Parameters.AddWithValue("@qty", qty);
                cmd.Parameters.AddWithValue("@price", price);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            MessageBox.Show("Order Added Successfully!");
            LoadData();
            ClearFields();
        }

        private void dgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvOrders.Rows[e.RowIndex];
                txtOrderID.Text = row.Cells["OrderID"].Value.ToString();
                txtCustomerName.Text = row.Cells["CustomerName"].Value.ToString();
                txtFoodName.Text = row.Cells["FoodName"].Value.ToString();
                txtQuantity.Text = row.Cells["Quantity"].Value.ToString();
                txtPrice.Text = row.Cells["Price"].Value.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtOrderID.Text, out int id))
            {
                MessageBox.Show("Select an order to update.");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty) || !decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Invalid Quantity or Price.");
                return;
            }

            using (SqlConnection con = new SqlConnection(GetConnectionString()))
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE FoodOrders SET CustomerName=@cust, FoodName=@food, Quantity=@qty, Price=@price WHERE OrderID=@id", con);
                cmd.Parameters.AddWithValue("@cust", txtCustomerName.Text.Trim());
                cmd.Parameters.AddWithValue("@food", txtFoodName.Text.Trim());
                cmd.Parameters.AddWithValue("@qty", qty);
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            MessageBox.Show("Order Updated!");
            LoadData();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtOrderID.Text, out int id))
            {
                MessageBox.Show("Select an order to delete.");
                return;
            }

            if (MessageBox.Show("Delete this order?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(GetConnectionString()))
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM FoodOrders WHERE OrderID=@id", con);
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }

                MessageBox.Show("Order Deleted!");
                LoadData();
                ClearFields();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(GetConnectionString()))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM FoodOrders WHERE CustomerName LIKE @kw OR FoodName LIKE @kw", con);
                da.SelectCommand.Parameters.AddWithValue("@kw", "%" + txtSearch.Text + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvOrders.DataSource = dt;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}
