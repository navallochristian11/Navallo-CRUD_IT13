namespace OrderingFoodTransaction_Navallo_IT11_2847
{
    partial class AdminDashboard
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
            this.tabOrders = new System.Windows.Forms.TabPage();
            this.tabFoodItems = new System.Windows.Forms.TabPage();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblWelcome = new System.Windows.Forms.Label();
            
            // Orders Tab Components
            this.dgvAllOrders = new System.Windows.Forms.DataGridView();
            this.pnlOrderActions = new System.Windows.Forms.Panel();
            this.lblSelectedOrder = new System.Windows.Forms.Label();
            this.txtSelectedOrderId = new System.Windows.Forms.TextBox();
            this.btnConfirmOrder = new System.Windows.Forms.Button();
            this.btnRejectOrder = new System.Windows.Forms.Button();
            this.btnCompleteOrder = new System.Windows.Forms.Button();
            this.btnRefreshOrders = new System.Windows.Forms.Button();
            
            // Food Items Tab Components
            this.pnlFoodForm = new System.Windows.Forms.Panel();
            this.lblFoodId = new System.Windows.Forms.Label();
            this.txtFoodId = new System.Windows.Forms.TextBox();
            this.lblFoodName = new System.Windows.Forms.Label();
            this.txtFoodName = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cboCategory = new System.Windows.Forms.ComboBox();
            this.lblFoodDescription = new System.Windows.Forms.Label();
            this.txtFoodDescription = new System.Windows.Forms.TextBox();
            this.lblFoodPrice = new System.Windows.Forms.Label();
            this.txtFoodPrice = new System.Windows.Forms.TextBox();
            this.chkAvailable = new System.Windows.Forms.CheckBox();
            this.btnAddFoodItem = new System.Windows.Forms.Button();
            this.btnUpdateFoodItem = new System.Windows.Forms.Button();
            this.btnDeleteFoodItem = new System.Windows.Forms.Button();
            this.btnClearFoodFields = new System.Windows.Forms.Button();
            this.dgvFoodItems = new System.Windows.Forms.DataGridView();
            
            // Initialize TabControl
            this.tabControl.SuspendLayout();
            this.tabOrders.SuspendLayout();
            this.tabFoodItems.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllOrders)).BeginInit();
            this.pnlOrderActions.SuspendLayout();
            this.pnlFoodForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFoodItems)).BeginInit();
            this.SuspendLayout();
            
            // tabControl
            this.tabControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl.Controls.Add(this.tabOrders);
            this.tabControl.Controls.Add(this.tabFoodItems);
            this.tabControl.Location = new System.Drawing.Point(12, 70);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(976, 568);
            this.tabControl.TabIndex = 0;
            
            // tabOrders
            this.tabOrders.Controls.Add(this.dgvAllOrders);
            this.tabOrders.Controls.Add(this.pnlOrderActions);
            this.tabOrders.Location = new System.Drawing.Point(4, 29);
            this.tabOrders.Name = "tabOrders";
            this.tabOrders.Padding = new System.Windows.Forms.Padding(3);
            this.tabOrders.Size = new System.Drawing.Size(968, 535);
            this.tabOrders.TabIndex = 0;
            this.tabOrders.Text = "Manage Orders";
            this.tabOrders.UseVisualStyleBackColor = true;
            
            // tabFoodItems
            this.tabFoodItems.Controls.Add(this.dgvFoodItems);
            this.tabFoodItems.Controls.Add(this.pnlFoodForm);
            this.tabFoodItems.Location = new System.Drawing.Point(4, 29);
            this.tabFoodItems.Name = "tabFoodItems";
            this.tabFoodItems.Padding = new System.Windows.Forms.Padding(3);
            this.tabFoodItems.Size = new System.Drawing.Size(968, 535);
            this.tabFoodItems.TabIndex = 1;
            this.tabFoodItems.Text = "Manage Food Items";
            this.tabFoodItems.UseVisualStyleBackColor = true;
            
            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.RoyalBlue;
            this.pnlHeader.Controls.Add(this.btnLogout);
            this.pnlHeader.Controls.Add(this.lblWelcome);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1000, 60);
            this.pnlHeader.TabIndex = 1;
            
            // btnLogout
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.BackColor = System.Drawing.Color.White;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btnLogout.Location = new System.Drawing.Point(888, 15);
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
            this.lblWelcome.Text = "Welcome, Admin!";
            
            // dgvAllOrders
            this.dgvAllOrders.AllowUserToAddRows = false;
            this.dgvAllOrders.AllowUserToDeleteRows = false;
            this.dgvAllOrders.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAllOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAllOrders.BackgroundColor = System.Drawing.Color.White;
            this.dgvAllOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllOrders.Location = new System.Drawing.Point(20, 80);
            this.dgvAllOrders.MultiSelect = false;
            this.dgvAllOrders.Name = "dgvAllOrders";
            this.dgvAllOrders.ReadOnly = true;
            this.dgvAllOrders.RowHeadersWidth = 51;
            this.dgvAllOrders.RowTemplate.Height = 29;
            this.dgvAllOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAllOrders.Size = new System.Drawing.Size(928, 435);
            this.dgvAllOrders.TabIndex = 0;
            this.dgvAllOrders.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAllOrders_CellClick);
            
            // pnlOrderActions
            this.pnlOrderActions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlOrderActions.Controls.Add(this.btnRefreshOrders);
            this.pnlOrderActions.Controls.Add(this.btnCompleteOrder);
            this.pnlOrderActions.Controls.Add(this.btnRejectOrder);
            this.pnlOrderActions.Controls.Add(this.btnConfirmOrder);
            this.pnlOrderActions.Controls.Add(this.txtSelectedOrderId);
            this.pnlOrderActions.Controls.Add(this.lblSelectedOrder);
            this.pnlOrderActions.Location = new System.Drawing.Point(20, 20);
            this.pnlOrderActions.Name = "pnlOrderActions";
            this.pnlOrderActions.Size = new System.Drawing.Size(928, 50);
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
            
            // btnConfirmOrder
            this.btnConfirmOrder.BackColor = System.Drawing.Color.ForestGreen;
            this.btnConfirmOrder.Enabled = false;
            this.btnConfirmOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmOrder.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnConfirmOrder.ForeColor = System.Drawing.Color.White;
            this.btnConfirmOrder.Location = new System.Drawing.Point(250, 10);
            this.btnConfirmOrder.Name = "btnConfirmOrder";
            this.btnConfirmOrder.Size = new System.Drawing.Size(150, 30);
            this.btnConfirmOrder.TabIndex = 2;
            this.btnConfirmOrder.Text = "Confirm Order";
            this.btnConfirmOrder.UseVisualStyleBackColor = false;
            this.btnConfirmOrder.Click += new System.EventHandler(this.btnConfirmOrder_Click);
            
            // btnRejectOrder
            this.btnRejectOrder.BackColor = System.Drawing.Color.Firebrick;
            this.btnRejectOrder.Enabled = false;
            this.btnRejectOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRejectOrder.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRejectOrder.ForeColor = System.Drawing.Color.White;
            this.btnRejectOrder.Location = new System.Drawing.Point(410, 10);
            this.btnRejectOrder.Name = "btnRejectOrder";
            this.btnRejectOrder.Size = new System.Drawing.Size(150, 30);
            this.btnRejectOrder.TabIndex = 3;
            this.btnRejectOrder.Text = "Reject Order";
            this.btnRejectOrder.UseVisualStyleBackColor = false;
            this.btnRejectOrder.Click += new System.EventHandler(this.btnRejectOrder_Click);
            
            // btnCompleteOrder
            this.btnCompleteOrder.BackColor = System.Drawing.Color.DarkOrange;
            this.btnCompleteOrder.Enabled = false;
            this.btnCompleteOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompleteOrder.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCompleteOrder.ForeColor = System.Drawing.Color.White;
            this.btnCompleteOrder.Location = new System.Drawing.Point(570, 10);
            this.btnCompleteOrder.Name = "btnCompleteOrder";
            this.btnCompleteOrder.Size = new System.Drawing.Size(150, 30);
            this.btnCompleteOrder.TabIndex = 4;
            this.btnCompleteOrder.Text = "Complete Order";
            this.btnCompleteOrder.UseVisualStyleBackColor = false;
            this.btnCompleteOrder.Click += new System.EventHandler(this.btnCompleteOrder_Click);
            
            // btnRefreshOrders
            this.btnRefreshOrders.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnRefreshOrders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshOrders.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefreshOrders.ForeColor = System.Drawing.Color.White;
            this.btnRefreshOrders.Location = new System.Drawing.Point(730, 10);
            this.btnRefreshOrders.Name = "btnRefreshOrders";
            this.btnRefreshOrders.Size = new System.Drawing.Size(150, 30);
            this.btnRefreshOrders.TabIndex = 5;
            this.btnRefreshOrders.Text = "Refresh Orders";
            this.btnRefreshOrders.UseVisualStyleBackColor = false;
            this.btnRefreshOrders.Click += new System.EventHandler(this.btnRefreshOrders_Click);
            
            // pnlFoodForm
            this.pnlFoodForm.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlFoodForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFoodForm.Controls.Add(this.btnClearFoodFields);
            this.pnlFoodForm.Controls.Add(this.btnDeleteFoodItem);
            this.pnlFoodForm.Controls.Add(this.btnUpdateFoodItem);
            this.pnlFoodForm.Controls.Add(this.btnAddFoodItem);
            this.pnlFoodForm.Controls.Add(this.chkAvailable);
            this.pnlFoodForm.Controls.Add(this.txtFoodPrice);
            this.pnlFoodForm.Controls.Add(this.lblFoodPrice);
            this.pnlFoodForm.Controls.Add(this.txtFoodDescription);
            this.pnlFoodForm.Controls.Add(this.lblFoodDescription);
            this.pnlFoodForm.Controls.Add(this.cboCategory);
            this.pnlFoodForm.Controls.Add(this.lblCategory);
            this.pnlFoodForm.Controls.Add(this.txtFoodName);
            this.pnlFoodForm.Controls.Add(this.lblFoodName);
            this.pnlFoodForm.Controls.Add(this.txtFoodId);
            this.pnlFoodForm.Controls.Add(this.lblFoodId);
            this.pnlFoodForm.Location = new System.Drawing.Point(20, 20);
            this.pnlFoodForm.Name = "pnlFoodForm";
            this.pnlFoodForm.Size = new System.Drawing.Size(928, 200);
            this.pnlFoodForm.TabIndex = 0;
            
            // lblFoodId
            this.lblFoodId.AutoSize = true;
            this.lblFoodId.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFoodId.Location = new System.Drawing.Point(20, 20);
            this.lblFoodId.Name = "lblFoodId";
            this.lblFoodId.Size = new System.Drawing.Size(70, 23);
            this.lblFoodId.TabIndex = 0;
            this.lblFoodId.Text = "Food ID:";
            
            // txtFoodId
            this.txtFoodId.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFoodId.Location = new System.Drawing.Point(150, 20);
            this.txtFoodId.Name = "txtFoodId";
            this.txtFoodId.ReadOnly = true;
            this.txtFoodId.Size = new System.Drawing.Size(100, 30);
            this.txtFoodId.TabIndex = 1;
            
            // lblFoodName
            this.lblFoodName.AutoSize = true;
            this.lblFoodName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFoodName.Location = new System.Drawing.Point(20, 60);
            this.lblFoodName.Name = "lblFoodName";
            this.lblFoodName.Size = new System.Drawing.Size(100, 23);
            this.lblFoodName.TabIndex = 2;
            this.lblFoodName.Text = "Food Name:";
            
            // txtFoodName
            this.txtFoodName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFoodName.Location = new System.Drawing.Point(150, 60);
            this.txtFoodName.Name = "txtFoodName";
            this.txtFoodName.Size = new System.Drawing.Size(250, 30);
            this.txtFoodName.TabIndex = 3;
            
            // lblCategory
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCategory.Location = new System.Drawing.Point(20, 100);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(80, 23);
            this.lblCategory.TabIndex = 4;
            this.lblCategory.Text = "Category:";
            
            // cboCategory
            this.cboCategory.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboCategory.FormattingEnabled = true;
            this.cboCategory.Items.AddRange(new object[] {
            "Main Course",
            "Appetizer",
            "Dessert",
            "Beverage",
            "Soup",
            "Salad",
            "Noodles",
            "Rice Meal"});
            this.cboCategory.Location = new System.Drawing.Point(150, 100);
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.Size = new System.Drawing.Size(250, 31);
            this.cboCategory.TabIndex = 5;
            
            // lblFoodDescription
            this.lblFoodDescription.AutoSize = true;
            this.lblFoodDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFoodDescription.Location = new System.Drawing.Point(20, 140);
            this.lblFoodDescription.Name = "lblFoodDescription";
            this.lblFoodDescription.Size = new System.Drawing.Size(100, 23);
            this.lblFoodDescription.TabIndex = 6;
            this.lblFoodDescription.Text = "Description:";
            
            // txtFoodDescription
            this.txtFoodDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFoodDescription.Location = new System.Drawing.Point(150, 140);
            this.txtFoodDescription.Name = "txtFoodDescription";
            this.txtFoodDescription.Size = new System.Drawing.Size(350, 30);
            this.txtFoodDescription.TabIndex = 7;
            
            // lblFoodPrice
            this.lblFoodPrice.AutoSize = true;
            this.lblFoodPrice.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFoodPrice.Location = new System.Drawing.Point(520, 20);
            this.lblFoodPrice.Name = "lblFoodPrice";
            this.lblFoodPrice.Size = new System.Drawing.Size(50, 23);
            this.lblFoodPrice.TabIndex = 8;
            this.lblFoodPrice.Text = "Price:";
            
            // txtFoodPrice
            this.txtFoodPrice.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFoodPrice.Location = new System.Drawing.Point(580, 20);
            this.txtFoodPrice.Name = "txtFoodPrice";
            this.txtFoodPrice.Size = new System.Drawing.Size(150, 30);
            this.txtFoodPrice.TabIndex = 9;
            
            // chkAvailable
            this.chkAvailable.AutoSize = true;
            this.chkAvailable.Checked = true;
            this.chkAvailable.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAvailable.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkAvailable.Location = new System.Drawing.Point(580, 60);
            this.chkAvailable.Name = "chkAvailable";
            this.chkAvailable.Size = new System.Drawing.Size(150, 27);
            this.chkAvailable.TabIndex = 10;
            this.chkAvailable.Text = "Available";
            this.chkAvailable.UseVisualStyleBackColor = true;
            
            // btnAddFoodItem
            this.btnAddFoodItem.BackColor = System.Drawing.Color.ForestGreen;
            this.btnAddFoodItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddFoodItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddFoodItem.ForeColor = System.Drawing.Color.White;
            this.btnAddFoodItem.Location = new System.Drawing.Point(520, 100);
            this.btnAddFoodItem.Name = "btnAddFoodItem";
            this.btnAddFoodItem.Size = new System.Drawing.Size(150, 30);
            this.btnAddFoodItem.TabIndex = 11;
            this.btnAddFoodItem.Text = "Add Food Item";
            this.btnAddFoodItem.UseVisualStyleBackColor = false;
            this.btnAddFoodItem.Click += new System.EventHandler(this.btnAddFoodItem_Click);
            
            // btnUpdateFoodItem
            this.btnUpdateFoodItem.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnUpdateFoodItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateFoodItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnUpdateFoodItem.ForeColor = System.Drawing.Color.White;
            this.btnUpdateFoodItem.Location = new System.Drawing.Point(680, 100);
            this.btnUpdateFoodItem.Name = "btnUpdateFoodItem";
            this.btnUpdateFoodItem.Size = new System.Drawing.Size(150, 30);
            this.btnUpdateFoodItem.TabIndex = 12;
            this.btnUpdateFoodItem.Text = "Update Food Item";
            this.btnUpdateFoodItem.UseVisualStyleBackColor = false;
            this.btnUpdateFoodItem.Click += new System.EventHandler(this.btnUpdateFoodItem_Click);
            
            // btnDeleteFoodItem
            this.btnDeleteFoodItem.BackColor = System.Drawing.Color.Firebrick;
            this.btnDeleteFoodItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteFoodItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDeleteFoodItem.ForeColor = System.Drawing.Color.White;
            this.btnDeleteFoodItem.Location = new System.Drawing.Point(520, 140);
            this.btnDeleteFoodItem.Name = "btnDeleteFoodItem";
            this.btnDeleteFoodItem.Size = new System.Drawing.Size(150, 30);
            this.btnDeleteFoodItem.TabIndex = 13;
            this.btnDeleteFoodItem.Text = "Delete Food Item";
            this.btnDeleteFoodItem.UseVisualStyleBackColor = false;
            this.btnDeleteFoodItem.Click += new System.EventHandler(this.btnDeleteFoodItem_Click);
            
            // btnClearFoodFields
            this.btnClearFoodFields.BackColor = System.Drawing.Color.DarkOrange;
            this.btnClearFoodFields.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearFoodFields.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClearFoodFields.ForeColor = System.Drawing.Color.White;
            this.btnClearFoodFields.Location = new System.Drawing.Point(680, 140);
            this.btnClearFoodFields.Name = "btnClearFoodFields";
            this.btnClearFoodFields.Size = new System.Drawing.Size(150, 30);
            this.btnClearFoodFields.TabIndex = 14;
            this.btnClearFoodFields.Text = "Clear Fields";
            this.btnClearFoodFields.UseVisualStyleBackColor = false;
            this.btnClearFoodFields.Click += new System.EventHandler(this.btnClearFoodFields_Click);
            
            // dgvFoodItems
            this.dgvFoodItems.AllowUserToAddRows = false;
            this.dgvFoodItems.AllowUserToDeleteRows = false;
            this.dgvFoodItems.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvFoodItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFoodItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvFoodItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFoodItems.Location = new System.Drawing.Point(20, 230);
            this.dgvFoodItems.MultiSelect = false;
            this.dgvFoodItems.Name = "dgvFoodItems";
            this.dgvFoodItems.ReadOnly = true;
            this.dgvFoodItems.RowHeadersWidth = 51;
            this.dgvFoodItems.RowTemplate.Height = 29;
            this.dgvFoodItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFoodItems.Size = new System.Drawing.Size(928, 285);
            this.dgvFoodItems.TabIndex = 1;
            this.dgvFoodItems.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFoodItems_CellClick);
            
            // AdminDashboard
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1300, 800);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.tabControl);
            this.MinimumSize = new System.Drawing.Size(1000, 700);
            this.Name = "AdminDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Dashboard - Food Ordering System";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.AdminDashboard_Load);
            this.tabControl.ResumeLayout(false);
            this.tabOrders.ResumeLayout(false);
            this.tabFoodItems.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllOrders)).EndInit();
            this.pnlOrderActions.ResumeLayout(false);
            this.pnlOrderActions.PerformLayout();
            this.pnlFoodForm.ResumeLayout(false);
            this.pnlFoodForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFoodItems)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabOrders;
        private System.Windows.Forms.TabPage tabFoodItems;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.DataGridView dgvAllOrders;
        private System.Windows.Forms.Panel pnlOrderActions;
        private System.Windows.Forms.Label lblSelectedOrder;
        private System.Windows.Forms.TextBox txtSelectedOrderId;
        private System.Windows.Forms.Button btnConfirmOrder;
        private System.Windows.Forms.Button btnRejectOrder;
        private System.Windows.Forms.Button btnCompleteOrder;
        private System.Windows.Forms.Button btnRefreshOrders;
        private System.Windows.Forms.Panel pnlFoodForm;
        private System.Windows.Forms.Label lblFoodId;
        private System.Windows.Forms.TextBox txtFoodId;
        private System.Windows.Forms.Label lblFoodName;
        private System.Windows.Forms.TextBox txtFoodName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.Label lblFoodDescription;
        private System.Windows.Forms.TextBox txtFoodDescription;
        private System.Windows.Forms.Label lblFoodPrice;
        private System.Windows.Forms.TextBox txtFoodPrice;
        private System.Windows.Forms.CheckBox chkAvailable;
        private System.Windows.Forms.Button btnAddFoodItem;
        private System.Windows.Forms.Button btnUpdateFoodItem;
        private System.Windows.Forms.Button btnDeleteFoodItem;
        private System.Windows.Forms.Button btnClearFoodFields;
        private System.Windows.Forms.DataGridView dgvFoodItems;
    }
}
