namespace RetailPulse.Forms
{
    partial class OrderForm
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
            dgvOrders = new DataGridView();
            txtOrderId = new TextBox();
            txtSku = new TextBox();
            txtQty = new TextBox();
            txtUnitPrice = new TextBox();
            txtDiscount = new TextBox();
            txtDeliveryFee = new TextBox();
            lblorderid = new Label();
            lblsku = new Label();
            lblqty = new Label();
            lblunitprice = new Label();
            lbldiscount = new Label();
            lbldeliveryfee = new Label();
            cmbPlatform = new ComboBox();
            cmbStatus = new ComboBox();
            chkCOD = new CheckBox();
            chkReturned = new CheckBox();
            chkPartialDelivery = new CheckBox();
            dtpOrderedAt = new DateTimePicker();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            SuspendLayout();
            // 
            // dgvOrders
            // 
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrders.Dock = DockStyle.Top;
            dgvOrders.Location = new Point(0, 0);
            dgvOrders.Name = "dgvOrders";
            dgvOrders.ReadOnly = true;
            dgvOrders.RowHeadersWidth = 51;
            dgvOrders.Size = new Size(1190, 300);
            dgvOrders.TabIndex = 0;
            // 
            // txtOrderId
            // 
            txtOrderId.Location = new Point(554, 353);
            txtOrderId.Name = "txtOrderId";
            txtOrderId.PlaceholderText = "Enter OrderId";
            txtOrderId.Size = new Size(313, 27);
            txtOrderId.TabIndex = 1;
            txtOrderId.TextAlign = HorizontalAlignment.Center;
            // 
            // txtSku
            // 
            txtSku.Location = new Point(554, 411);
            txtSku.Name = "txtSku";
            txtSku.PlaceholderText = "Enter Sku";
            txtSku.Size = new Size(313, 27);
            txtSku.TabIndex = 2;
            txtSku.TextAlign = HorizontalAlignment.Center;
            // 
            // txtQty
            // 
            txtQty.Location = new Point(554, 466);
            txtQty.Name = "txtQty";
            txtQty.PlaceholderText = "Enter Quantity";
            txtQty.Size = new Size(313, 27);
            txtQty.TabIndex = 3;
            txtQty.TextAlign = HorizontalAlignment.Center;
            // 
            // txtUnitPrice
            // 
            txtUnitPrice.Location = new Point(554, 519);
            txtUnitPrice.Name = "txtUnitPrice";
            txtUnitPrice.PlaceholderText = "Enter Unit Price";
            txtUnitPrice.Size = new Size(313, 27);
            txtUnitPrice.TabIndex = 4;
            txtUnitPrice.TextAlign = HorizontalAlignment.Center;
            // 
            // txtDiscount
            // 
            txtDiscount.Location = new Point(554, 575);
            txtDiscount.Name = "txtDiscount";
            txtDiscount.PlaceholderText = "Enter Discount";
            txtDiscount.Size = new Size(313, 27);
            txtDiscount.TabIndex = 5;
            txtDiscount.TextAlign = HorizontalAlignment.Center;
            // 
            // txtDeliveryFee
            // 
            txtDeliveryFee.Location = new Point(554, 639);
            txtDeliveryFee.Name = "txtDeliveryFee";
            txtDeliveryFee.PlaceholderText = "Enter Delivery Fee";
            txtDeliveryFee.Size = new Size(313, 27);
            txtDeliveryFee.TabIndex = 6;
            txtDeliveryFee.TextAlign = HorizontalAlignment.Center;
            // 
            // lblorderid
            // 
            lblorderid.AutoSize = true;
            lblorderid.Location = new Point(345, 360);
            lblorderid.Name = "lblorderid";
            lblorderid.Size = new Size(60, 20);
            lblorderid.TabIndex = 7;
            lblorderid.Text = "OrderId";
            // 
            // lblsku
            // 
            lblsku.AutoSize = true;
            lblsku.Location = new Point(345, 418);
            lblsku.Name = "lblsku";
            lblsku.Size = new Size(36, 20);
            lblsku.TabIndex = 8;
            lblsku.Text = "SKU";
            // 
            // lblqty
            // 
            lblqty.AutoSize = true;
            lblqty.Location = new Point(345, 473);
            lblqty.Name = "lblqty";
            lblqty.Size = new Size(65, 20);
            lblqty.TabIndex = 9;
            lblqty.Text = "Quantity";
            // 
            // lblunitprice
            // 
            lblunitprice.AutoSize = true;
            lblunitprice.Location = new Point(345, 526);
            lblunitprice.Name = "lblunitprice";
            lblunitprice.Size = new Size(72, 20);
            lblunitprice.TabIndex = 10;
            lblunitprice.Text = "Unit Price";
            // 
            // lbldiscount
            // 
            lbldiscount.AutoSize = true;
            lbldiscount.Location = new Point(345, 582);
            lbldiscount.Name = "lbldiscount";
            lbldiscount.Size = new Size(67, 20);
            lbldiscount.TabIndex = 11;
            lbldiscount.Text = "Discount";
            // 
            // lbldeliveryfee
            // 
            lbldeliveryfee.AutoSize = true;
            lbldeliveryfee.Location = new Point(345, 646);
            lbldeliveryfee.Name = "lbldeliveryfee";
            lbldeliveryfee.Size = new Size(90, 20);
            lbldeliveryfee.TabIndex = 12;
            lbldeliveryfee.Text = "Delivery Fee";
            // 
            // cmbPlatform
            // 
            cmbPlatform.FormattingEnabled = true;
            cmbPlatform.Location = new Point(345, 701);
            cmbPlatform.Name = "cmbPlatform";
            cmbPlatform.Size = new Size(151, 28);
            cmbPlatform.TabIndex = 13;
            cmbPlatform.Text = "Platform";
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(345, 755);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(151, 28);
            cmbStatus.TabIndex = 15;
            cmbStatus.Text = "Status";
            // 
            // chkCOD
            // 
            chkCOD.AutoSize = true;
            chkCOD.Location = new Point(348, 799);
            chkCOD.Name = "chkCOD";
            chkCOD.Size = new Size(62, 24);
            chkCOD.TabIndex = 16;
            chkCOD.Text = "COD";
            chkCOD.UseVisualStyleBackColor = true;
            // 
            // chkReturned
            // 
            chkReturned.AutoSize = true;
            chkReturned.Location = new Point(348, 841);
            chkReturned.Name = "chkReturned";
            chkReturned.Size = new Size(91, 24);
            chkReturned.TabIndex = 17;
            chkReturned.Text = "Returned";
            chkReturned.UseVisualStyleBackColor = true;
            // 
            // chkPartialDelivery
            // 
            chkPartialDelivery.AutoSize = true;
            chkPartialDelivery.Location = new Point(348, 884);
            chkPartialDelivery.Name = "chkPartialDelivery";
            chkPartialDelivery.Size = new Size(130, 24);
            chkPartialDelivery.TabIndex = 18;
            chkPartialDelivery.Text = "Partial Delivery";
            chkPartialDelivery.UseVisualStyleBackColor = true;
            // 
            // dtpOrderedAt
            // 
            dtpOrderedAt.Location = new Point(348, 930);
            dtpOrderedAt.Name = "dtpOrderedAt";
            dtpOrderedAt.Size = new Size(250, 27);
            dtpOrderedAt.TabIndex = 19;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(275, 985);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(164, 50);
            btnAdd.TabIndex = 20;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(481, 985);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(133, 50);
            btnUpdate.TabIndex = 21;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(678, 985);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(147, 50);
            btnDelete.TabIndex = 22;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(903, 985);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(133, 50);
            btnRefresh.TabIndex = 23;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // OrderForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1190, 1047);
            Controls.Add(btnRefresh);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(dtpOrderedAt);
            Controls.Add(chkPartialDelivery);
            Controls.Add(chkReturned);
            Controls.Add(chkCOD);
            Controls.Add(cmbStatus);
            Controls.Add(cmbPlatform);
            Controls.Add(lbldeliveryfee);
            Controls.Add(lbldiscount);
            Controls.Add(lblunitprice);
            Controls.Add(lblqty);
            Controls.Add(lblsku);
            Controls.Add(lblorderid);
            Controls.Add(txtDeliveryFee);
            Controls.Add(txtDiscount);
            Controls.Add(txtUnitPrice);
            Controls.Add(txtQty);
            Controls.Add(txtSku);
            Controls.Add(txtOrderId);
            Controls.Add(dgvOrders);
            Name = "OrderForm";
            Text = "OrderForm";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvOrders;
        private TextBox txtOrderId;
        private TextBox txtSku;
        private TextBox txtQty;
        private TextBox txtUnitPrice;
        private TextBox txtDiscount;
        private TextBox txtDeliveryFee;
        private Label lblorderid;
        private Label lblsku;
        private Label lblqty;
        private Label lblunitprice;
        private Label lbldiscount;
        private Label lbldeliveryfee;
        private ComboBox cmbPlatform;
        private ComboBox cmbStatus;
        private CheckBox chkCOD;
        private CheckBox chkReturned;
        private CheckBox chkPartialDelivery;
        private DateTimePicker dtpOrderedAt;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnRefresh;
    }
}