namespace OrderingFoodTransaction_Navallo_IT11_2847
{
    partial class CustomerDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPlaceOrder = new System.Windows.Forms.TabPage();
            this.tabMyOrders = new System.Windows.Forms.TabPage();
            this.tabMenu = new System.Windows.Forms.TabPage();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblWelcome = new System.Windows.Forms.Label();
            
            // Place Order Tab Components
            this.pnlOrderForm = new System.Windows.Forms.Panel();
            this.lblFoodItem = new System.Windows.Forms.Label();
            this.cboFoodItems = new System.Windows.Forms.ComboBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.nudQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.btnPlaceOrder = new System.Windows.Forms.Button();
            
            // My Orders Tab Components
            this.dgvMyOrders = new System.Windows.Forms.DataGridView();
            this.pnlOrderActions = new System.Windows.Forms.Panel();
            this.lblSelectedOrder = new System.Windows.Forms.Label();
            this.txtSelectedOrderId = new System.Windows.Forms.TextBox();
            this.btnCancelOrder = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            
            // Menu Tab Components
            this.dgvMenu = new System.Windows.Forms.DataGridView();
            
            // Initialize TabControl
            this.tabControl.SuspendLayout();
            this.tabPlaceOrder.SuspendLayout();
            this.tabMyOrders.SuspendLayout();
            this.tabMenu.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlOrderForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyOrders)).BeginInit();
            this.pnlOrderActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).BeginInit();
            this.SuspendLayout();
            
            // tabControl
            this.tabControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl.Controls.Add(this.tabPlaceOrder);
            this.tabControl.Controls.Add(this.tabMyOrders);
            this.tabControl.Controls.Add(this.tabMenu);
            this.tabControl.Location = new System.Drawing.Point(12, 70);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(876, 468);
            this.tabControl.TabIndex = 0;
            
            // tabPlaceOrder
            this.tabPlaceOrder.Controls.Add(this.pnlOrderForm);
            this.tabPlaceOrder.Location = new System.Drawing.Point(4, 29);
            this.tabPlaceOrder.Name = "tabPlaceOrder";
            this.tabPlaceOrder.Padding = new System.Windows.Forms.Padding(3);
            this.tabPlaceOrder.Size = new System.Drawing.Size(868, 435);
            this.tabPlaceOrder.TabIndex = 0;
            this.tabPlaceOrder.Text = "Place Order";
            this.tabPlaceOrder.UseVisualStyleBackColor = true;
            
            // tabMyOrders
            this.tabMyOrders.Controls.Add(this.dgvMyOrders);
            this.tabMyOrders.Controls.Add(this.pnlOrderActions);
            this.tabMyOrders.Location = new System.Drawing.Point(4, 29);
            this.tabMyOrders.Name = "tabMyOrders";
            this.tabMyOrders.Padding = new System.Windows.Forms.Padding(3);
            this.tabMyOrders.Size = new System.Drawing.Size(868, 435);
            this.tabMyOrders.TabIndex = 1;
            this.tabMyOrders.Text = "My Orders";
            this.tabMyOrders.UseVisualStyleBackColor = true;
            
            // tabMenu
            this.tabMenu.Controls.Add(this.dgvMenu);
            this.tabMenu.Location = new System.Drawing.Point(4, 29);
            this.tabMenu.Name = "tabMenu";
            this.tabMenu.Padding = new System.Windows.Forms.Padding(3);
            this.tabMenu.Size = new System.Drawing.Size(868, 435);
            this.tabMenu.TabIndex = 2;
            this.tabMenu.Text = "Menu";
            this.tabMenu.UseVisualStyleBackColor = true;
            
            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.RoyalBlue;
            this.pnlHeader.Controls.Add(this.btnLogout);
            this.pnlHeader.Controls.Add(this.lblWelcome);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(900, 60);
            this.pnlHeader.TabIndex = 1;
            
            // btnLogout
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.BackColor = System.Drawing.Color.White;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnLogout.Location = new System.Drawing.Point(788, 15);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(100, 30);
            this.btnLogout.TabIndex = 1;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            
            // lblWelcome
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(20, 15);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(200, 28);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome, Customer!";
            
            // pnlOrderForm
            this.pnlOrderForm.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlOrderForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOrderForm.Controls.Add(this.btnPlaceOrder);
            this.pnlOrderForm.Controls.Add(this.txtDescription);
            this.pnlOrderForm.Controls.Add(this.lblDescription);
            this.pnlOrderForm.Controls.Add(this.txtTotal);
            this.pnlOrderForm.Controls.Add(this.lblTotal);
            this.pnlOrderForm.Controls.Add(this.txtPrice);
            this.pnlOrderForm.Controls.Add(this.lblPrice);
            this.pnlOrderForm.Controls.Add(this.nudQuantity);
            this.pnlOrderForm.Controls.Add(this.lblQuantity);
            this.pnlOrderForm.Controls.Add(this.cboFoodItems);
            this.pnlOrderForm.Controls.Add(this.lblFoodItem);
            this.pnlOrderForm.Location = new System.Drawing.Point(20, 20);
            this.pnlOrderForm.Name = "pnlOrderForm";
            this.pnlOrderForm.Size = new System.Drawing.Size(828, 395);
            this.pnlOrderForm.TabIndex = 0;
            
            // lblFoodItem
            this.lblFoodItem.AutoSize = true;
            this.lblFoodItem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFoodItem.Location = new System.Drawing.Point(20, 20);
            this.lblFoodItem.Name = "lblFoodItem";
            this.lblFoodItem.Size = new System.Drawing.Size(90, 23);
            this.lblFoodItem.TabIndex = 0;
            this.lblFoodItem.Text = "Food Item:";
            
            // cboFoodItems
            this.cboFoodItems.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFoodItems.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboFoodItems.FormattingEnabled = true;
            this.cboFoodItems.Location = new System.Drawing.Point(150, 20);
            this.cboFoodItems.Name = "cboFoodItems";
            this.cboFoodItems.Size = new System.Drawing.Size(300, 31);
            this.cboFoodItems.TabIndex = 1;
            this.cboFoodItems.SelectedIndexChanged += new System.EventHandler(this.cboFoodItems_SelectedIndexChanged);
            
            // lblQuantity
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblQuantity.Location = new System.Drawing.Point(20, 70);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(80, 23);
            this.lblQuantity.TabIndex = 2;
            this.lblQuantity.Text = "Quantity:";
            
            // nudQuantity
            this.nudQuantity.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudQuantity.Location = new System.Drawing.Point(150, 70);
            this.nudQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQuantity.Name = "nudQuantity";
            this.nudQuantity.Size = new System.Drawing.Size(120, 30);
            this.nudQuantity.TabIndex = 3;
            this.nudQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQuantity.ValueChanged += new System.EventHandler(this.nudQuantity_ValueChanged);
            
            // lblPrice
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPrice.Location = new System.Drawing.Point(20, 120);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(50, 23);
            this.lblPrice.TabIndex = 4;
            this.lblPrice.Text = "Price:";
            
            // txtPrice
            this.txtPrice.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPrice.Location = new System.Drawing.Point(150, 120);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.ReadOnly = true;
            this.txtPrice.Size = new System.Drawing.Size(150, 30);
            this.txtPrice.TabIndex = 5;
            
            // lblTotal
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTotal.Location = new System.Drawing.Point(20, 170);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(50, 23);
            this.lblTotal.TabIndex = 6;
            this.lblTotal.Text = "Total:";
            
            // txtTotal
            this.txtTotal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTotal.Location = new System.Drawing.Point(150, 170);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.ReadOnly = true;
            this.txtTotal.Size = new System.Drawing.Size(150, 30);
            this.txtTotal.TabIndex = 7;
            
            // lblDescription
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDescription.Location = new System.Drawing.Point(20, 220);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(100, 23);
            this.lblDescription.TabIndex = 8;
            this.lblDescription.Text = "Description:";
            
            // txtDescription
            this.txtDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDescription.Location = new System.Drawing.Point(150, 220);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ReadOnly = true;
            this.txtDescription.Size = new System.Drawing.Size(400, 80);
            this.txtDescription.TabIndex = 9;
            
            // btnPlaceOrder
            this.btnPlaceOrder.BackColor = System.Drawing.Color.ForestGreen;
            this.btnPlaceOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlaceOrder.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPlaceOrder.ForeColor = System.Drawing.Color.White;
            this.btnPlaceOrder.Location = new System.Drawing.Point(150, 320);
            this.btnPlaceOrder.Name = "btnPlaceOrder";
            this.btnPlaceOrder.Size = new System.Drawing.Size(200, 40);
            this.btnPlaceOrder.TabIndex = 10;
            this.btnPlaceOrder.Text = "Place Order";
            this.btnPlaceOrder.UseVisualStyleBackColor = false;
            this.btnPlaceOrder.Click += new System.EventHandler(this.btnPlaceOrder_Click);
            
            // dgvMyOrders
            this.dgvMyOrders.AllowUserToAddRows = false;
            this.dgvMyOrders.AllowUserToDeleteRows = false;
            this.dgvMyOrders.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMyOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMyOrders.BackgroundColor = System.Drawing.Color.White;
            this.dgvMyOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMyOrders.Location = new System.Drawing.Point(20, 80);
            this.dgvMyOrders.MultiSelect = false;
            this.dgvMyOrders.Name = "dgvMyOrders";
            this.dgvMyOrders.ReadOnly = true;
            this.dgvMyOrders.RowHeadersWidth = 51;
            this.dgvMyOrders.RowTemplate.Height = 29;
            this.dgvMyOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMyOrders.Size = new System.Drawing.Size(828, 335);
            this.dgvMyOrders.TabIndex = 0;
            this.dgvMyOrders.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMyOrders_CellClick);
            
            // pnlOrderActions
            this.pnlOrderActions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlOrderActions.Controls.Add(this.btnRefresh);
            this.pnlOrderActions.Controls.Add(this.btnCancelOrder);
            this.pnlOrderActions.Controls.Add(this.txtSelectedOrderId);
            this.pnlOrderActions.Controls.Add(this.lblSelectedOrder);
            this.pnlOrderActions.Location = new System.Drawing.Point(20, 20);
            this.pnlOrderActions.Name = "pnlOrderActions";
            this.pnlOrderActions.Size = new System.Drawing.Size(828, 50);
            this.pnlOrderActions.TabIndex = 1;
            
            // lblSelectedOrder
            this.lblSelectedOrder.AutoSize = true;
            this.lblSelectedOrder.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSelectedOrder.Location = new System.Drawing.Point(10, 15);
            this.lblSelectedOrder.Name = "lblSelectedOrder";
            this.lblSelectedOrder.Size = new System.Drawing.Size(120, 23);
            this.lblSelectedOrder.TabIndex = 0;
            this.lblSelectedOrder.Text = "Selected Order:";
            
            // txtSelectedOrderId
            this.txtSelectedOrderId.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSelectedOrderId.Location = new System.Drawing.Point(140, 10);
            this.txtSelectedOrderId.Name = "txtSelectedOrderId";
            this.txtSelectedOrderId.ReadOnly = true;
            this.txtSelectedOrderId.Size = new System.Drawing.Size(100, 30);
            this.txtSelectedOrderId.TabIndex = 1;
            
            // btnCancelOrder
            this.btnCancelOrder.BackColor = System.Drawing.Color.Firebrick;
            this.btnCancelOrder.Enabled = false;
            this.btnCancelOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelOrder.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancelOrder.ForeColor = System.Drawing.Color.White;
            this.btnCancelOrder.Location = new System.Drawing.Point(250, 10);
            this.btnCancelOrder.Name = "btnCancelOrder";
            this.btnCancelOrder.Size = new System.Drawing.Size(150, 30);
            this.btnCancelOrder.TabIndex = 2;
            this.btnCancelOrder.Text = "Cancel Order";
            this.btnCancelOrder.UseVisualStyleBackColor = false;
            this.btnCancelOrder.Click += new System.EventHandler(this.btnCancelOrder_Click);
            
            // btnRefresh
            this.btnRefresh.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(410, 10);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(150, 30);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "Refresh Orders";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            
            // dgvMenu
            this.dgvMenu.AllowUserToAddRows = false;
            this.dgvMenu.AllowUserToDeleteRows = false;
            this.dgvMenu.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMenu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMenu.BackgroundColor = System.Drawing.Color.White;
            this.dgvMenu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMenu.Location = new System.Drawing.Point(20, 20);
            this.dgvMenu.MultiSelect = false;
            this.dgvMenu.Name = "dgvMenu";
            this.dgvMenu.ReadOnly = true;
            this.dgvMenu.RowHeadersWidth = 51;
            this.dgvMenu.RowTemplate.Height = 29;
            this.dgvMenu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMenu.Size = new System.Drawing.Size(828, 395);
            this.dgvMenu.TabIndex = 0;
            
            // CustomerDashboard
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1300, 800);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.tabControl);
            this.MinimumSize = new System.Drawing.Size(1000, 700);
            this.Name = "CustomerDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Customer Dashboard - Food Ordering System";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.CustomerDashboard_Load);
            this.tabControl.ResumeLayout(false);
            this.tabPlaceOrder.ResumeLayout(false);
            this.tabMyOrders.ResumeLayout(false);
            this.tabMenu.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlOrderForm.ResumeLayout(false);
            this.pnlOrderForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyOrders)).EndInit();
            this.pnlOrderActions.ResumeLayout(false);
            this.pnlOrderActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabPlaceOrder;
        private System.Windows.Forms.TabPage tabMyOrders;
        private System.Windows.Forms.TabPage tabMenu;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlOrderForm;
        private System.Windows.Forms.Label lblFoodItem;
        private System.Windows.Forms.ComboBox cboFoodItems;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown nudQuantity;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Button btnPlaceOrder;
        private System.Windows.Forms.DataGridView dgvMyOrders;
        private System.Windows.Forms.Panel pnlOrderActions;
        private System.Windows.Forms.Label lblSelectedOrder;
        private System.Windows.Forms.TextBox txtSelectedOrderId;
        private System.Windows.Forms.Button btnCancelOrder;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvMenu;
    }
}
