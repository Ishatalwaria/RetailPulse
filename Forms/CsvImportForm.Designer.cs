namespace RetailPulse.Forms
{
    partial class CsvImportForm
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
            btnBrowse = new Button();
            btnImport = new Button();
            txtFilePath = new TextBox();
            dgvPreview = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvPreview).BeginInit();
            SuspendLayout();
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(565, 71);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(125, 40);
            btnBrowse.TabIndex = 0;
            btnBrowse.Text = "Browse";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // btnImport
            // 
            btnImport.Location = new Point(305, 154);
            btnImport.Name = "btnImport";
            btnImport.Size = new Size(150, 55);
            btnImport.TabIndex = 1;
            btnImport.Text = "Import";
            btnImport.UseVisualStyleBackColor = true;
            btnImport.Click += btnImport_Click;
            // 
            // txtFilePath
            // 
            txtFilePath.Location = new Point(46, 78);
            txtFilePath.Name = "txtFilePath";
            txtFilePath.PlaceholderText = "Enter File Path";
            txtFilePath.Size = new Size(476, 27);
            txtFilePath.TabIndex = 2;
            // 
            // dgvPreview
            // 
            dgvPreview.AllowUserToAddRows = false;
            dgvPreview.AllowUserToDeleteRows = false;
            dgvPreview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPreview.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPreview.Dock = DockStyle.Bottom;
            dgvPreview.Location = new Point(0, 262);
            dgvPreview.MultiSelect = false;
            dgvPreview.Name = "dgvPreview";
            dgvPreview.ReadOnly = true;
            dgvPreview.RowHeadersWidth = 51;
            dgvPreview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPreview.Size = new Size(800, 500);
            dgvPreview.TabIndex = 3;
            // 
            // CsvImportForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvPreview);
            Controls.Add(txtFilePath);
            Controls.Add(btnImport);
            Controls.Add(btnBrowse);
            Name = "CsvImportForm";
            Text = "CsvImport";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)dgvPreview).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBrowse;
        private Button btnImport;
        private TextBox txtFilePath;
        private DataGridView dgvPreview;
    }
}