namespace RetailPulse.Forms
{
    partial class ProductForm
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
            dgvProducts = new DataGridView();
            lblsku = new Label();
            lblname = new Label();
            lblcategory = new Label();
            lblmrp = new Label();
            lblcostprice = new Label();
            lblstockquantity = new Label();
            lblreorderlevel = new Label();
            txtSku = new TextBox();
            txtName = new TextBox();
            txtCategory = new TextBox();
            txtMrp = new TextBox();
            txtCostPrice = new TextBox();
            txtStockQty = new TextBox();
            txtReorderLevel = new TextBox();
            chkActive = new CheckBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();
            // 
            // dgvProducts
            // 
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Dock = DockStyle.Top;
            dgvProducts.Location = new Point(0, 0);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersWidth = 51;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(800, 241);
            dgvProducts.TabIndex = 0;
            dgvProducts.CellClick += dgvProducts_CellClick;
            // 
            // lblsku
            // 
            lblsku.AutoSize = true;
            lblsku.Location = new Point(209, 344);
            lblsku.Name = "lblsku";
            lblsku.Size = new Size(36, 20);
            lblsku.TabIndex = 1;
            lblsku.Text = "SKU";
            // 
            // lblname
            // 
            lblname.AutoSize = true;
            lblname.Location = new Point(196, 389);
            lblname.Name = "lblname";
            lblname.Size = new Size(49, 20);
            lblname.TabIndex = 2;
            lblname.Text = "Name";
            // 
            // lblcategory
            // 
            lblcategory.AutoSize = true;
            lblcategory.Location = new Point(176, 438);
            lblcategory.Name = "lblcategory";
            lblcategory.Size = new Size(69, 20);
            lblcategory.TabIndex = 3;
            lblcategory.Text = "Category";
            // 
            // lblmrp
            // 
            lblmrp.AutoSize = true;
            lblmrp.Location = new Point(206, 484);
            lblmrp.Name = "lblmrp";
            lblmrp.Size = new Size(39, 20);
            lblmrp.TabIndex = 4;
            lblmrp.Text = "MRP";
            // 
            // lblcostprice
            // 
            lblcostprice.AutoSize = true;
            lblcostprice.Location = new Point(171, 527);
            lblcostprice.Name = "lblcostprice";
            lblcostprice.Size = new Size(74, 20);
            lblcostprice.TabIndex = 5;
            lblcostprice.Text = "Cost Price";
            // 
            // lblstockquantity
            // 
            lblstockquantity.AutoSize = true;
            lblstockquantity.Location = new Point(140, 575);
            lblstockquantity.Name = "lblstockquantity";
            lblstockquantity.Size = new Size(105, 20);
            lblstockquantity.TabIndex = 6;
            lblstockquantity.Text = "Stock Quantity";
            // 
            // lblreorderlevel
            // 
            lblreorderlevel.AutoSize = true;
            lblreorderlevel.Location = new Point(145, 624);
            lblreorderlevel.Name = "lblreorderlevel";
            lblreorderlevel.Size = new Size(100, 20);
            lblreorderlevel.TabIndex = 7;
            lblreorderlevel.Text = "Reorder Level";
            // 
            // txtSku
            // 
            txtSku.Location = new Point(359, 337);
            txtSku.Name = "txtSku";
            txtSku.PlaceholderText = "Enter SKU";
            txtSku.Size = new Size(293, 27);
            txtSku.TabIndex = 8;
            // 
            // txtName
            // 
            txtName.Location = new Point(359, 382);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "Enter Name";
            txtName.Size = new Size(293, 27);
            txtName.TabIndex = 9;
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(359, 431);
            txtCategory.Name = "txtCategory";
            txtCategory.PlaceholderText = "Enter Category";
            txtCategory.Size = new Size(293, 27);
            txtCategory.TabIndex = 10;
            // 
            // txtMrp
            // 
            txtMrp.Location = new Point(359, 477);
            txtMrp.Name = "txtMrp";
            txtMrp.PlaceholderText = "Enter Mrp";
            txtMrp.Size = new Size(293, 27);
            txtMrp.TabIndex = 11;
            // 
            // txtCostPrice
            // 
            txtCostPrice.Location = new Point(359, 520);
            txtCostPrice.Name = "txtCostPrice";
            txtCostPrice.PlaceholderText = "Enter Cost Price";
            txtCostPrice.Size = new Size(293, 27);
            txtCostPrice.TabIndex = 12;
            // 
            // txtStockQty
            // 
            txtStockQty.Location = new Point(359, 568);
            txtStockQty.Name = "txtStockQty";
            txtStockQty.PlaceholderText = "Enter Stock Quantity";
            txtStockQty.Size = new Size(293, 27);
            txtStockQty.TabIndex = 13;
            // 
            // txtReorderLevel
            // 
            txtReorderLevel.Location = new Point(359, 617);
            txtReorderLevel.Name = "txtReorderLevel";
            txtReorderLevel.PlaceholderText = "Enter Reorder Level";
            txtReorderLevel.Size = new Size(293, 27);
            txtReorderLevel.TabIndex = 14;
            // 
            // chkActive
            // 
            chkActive.AutoSize = true;
            chkActive.Location = new Point(297, 674);
            chkActive.Name = "chkActive";
            chkActive.Size = new Size(72, 24);
            chkActive.TabIndex = 15;
            chkActive.Text = "Active";
            chkActive.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(32, 722);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(148, 57);
            btnAdd.TabIndex = 16;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(206, 723);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(146, 56);
            btnUpdate.TabIndex = 17;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(377, 723);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(154, 56);
            btnDelete.TabIndex = 18;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(556, 722);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(172, 53);
            btnRefresh.TabIndex = 19;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // ProductForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 872);
            Controls.Add(btnRefresh);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(chkActive);
            Controls.Add(txtReorderLevel);
            Controls.Add(txtStockQty);
            Controls.Add(txtCostPrice);
            Controls.Add(txtMrp);
            Controls.Add(txtCategory);
            Controls.Add(txtName);
            Controls.Add(txtSku);
            Controls.Add(lblreorderlevel);
            Controls.Add(lblstockquantity);
            Controls.Add(lblcostprice);
            Controls.Add(lblmrp);
            Controls.Add(lblcategory);
            Controls.Add(lblname);
            Controls.Add(lblsku);
            Controls.Add(dgvProducts);
            Name = "ProductForm";
            Text = "Product Management";
            WindowState = FormWindowState.Maximized;
            Load += ProductForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvProducts;
        private Label lblsku;
        private Label lblname;
        private Label lblcategory;
        private Label lblmrp;
        private Label lblcostprice;
        private Label lblstockquantity;
        private Label lblreorderlevel;
        private TextBox txtSku;
        private TextBox txtName;
        private TextBox txtCategory;
        private TextBox txtMrp;
        private TextBox txtCostPrice;
        private TextBox txtStockQty;
        private TextBox txtReorderLevel;
        private CheckBox chkActive;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnRefresh;
    }
}