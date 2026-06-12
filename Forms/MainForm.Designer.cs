namespace RetailPulse
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnproducts = new Button();
            btnorders = new Button();
            btncsvimports = new Button();
            btnreports = new Button();
            SuspendLayout();
            // 
            // btnproducts
            // 
            btnproducts.Location = new Point(42, 84);
            btnproducts.Name = "btnproducts";
            btnproducts.Size = new Size(140, 51);
            btnproducts.TabIndex = 0;
            btnproducts.Text = "Products";
            btnproducts.UseVisualStyleBackColor = true;
            btnproducts.Click += btnproducts_Click;
            // 
            // btnorders
            // 
            btnorders.Location = new Point(216, 84);
            btnorders.Name = "btnorders";
            btnorders.Size = new Size(140, 51);
            btnorders.TabIndex = 1;
            btnorders.Text = "Orders";
            btnorders.UseVisualStyleBackColor = true;
            btnorders.Click += btnOrders_Click;
            // 
            // btncsvimports
            // 
            btncsvimports.Location = new Point(388, 84);
            btncsvimports.Name = "btncsvimports";
            btncsvimports.Size = new Size(138, 51);
            btncsvimports.TabIndex = 2;
            btncsvimports.Text = "CSV Imports";
            btncsvimports.UseVisualStyleBackColor = true;
            btncsvimports.Click += btnCsvImport_Click;
            // 
            // btnreports
            // 
            btnreports.Location = new Point(568, 84);
            btnreports.Name = "btnreports";
            btnreports.Size = new Size(135, 51);
            btnreports.TabIndex = 3;
            btnreports.Text = "Reports";
            btnreports.UseVisualStyleBackColor = true;
            btnreports.Click += btnReports_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnreports);
            Controls.Add(btncsvimports);
            Controls.Add(btnorders);
            Controls.Add(btnproducts);
            Name = "MainForm";
            Text = "RetailPulse Dashboard";
            WindowState = FormWindowState.Maximized;
            ResumeLayout(false);
        }

        #endregion

        private Button btnproducts;
        private Button btnorders;
        private Button btncsvimports;
        private Button btnreports;
    }
}
