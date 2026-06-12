namespace RetailPulse.Forms
{
    partial class ReportForm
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
            dgvReport = new DataGridView();
            btnPlatformSummary = new Button();
            btnTopSku = new Button();
            btnReorderAlert = new Button();
            btnReconcillation = new Button();
            dtpReportDate = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            SuspendLayout();
            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReport.Dock = DockStyle.Top;
            dgvReport.Location = new Point(0, 0);
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dgvReport.RowHeadersWidth = 51;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.Size = new Size(1009, 350);
            dgvReport.TabIndex = 0;
            // 
            // btnPlatformSummary
            // 
            btnPlatformSummary.Location = new Point(54, 432);
            btnPlatformSummary.Name = "btnPlatformSummary";
            btnPlatformSummary.Size = new Size(147, 58);
            btnPlatformSummary.TabIndex = 1;
            btnPlatformSummary.Text = "Platform Summary";
            btnPlatformSummary.UseVisualStyleBackColor = true;
            btnPlatformSummary.Click += btnPlatformSummary_Click;
            // 
            // btnTopSku
            // 
            btnTopSku.Location = new Point(285, 432);
            btnTopSku.Name = "btnTopSku";
            btnTopSku.Size = new Size(153, 58);
            btnTopSku.TabIndex = 2;
            btnTopSku.Text = "Top Sku";
            btnTopSku.UseVisualStyleBackColor = true;
            btnTopSku.Click += btnTopSku_Click;
            // 
            // btnReorderAlert
            // 
            btnReorderAlert.Location = new Point(530, 432);
            btnReorderAlert.Name = "btnReorderAlert";
            btnReorderAlert.Size = new Size(156, 55);
            btnReorderAlert.TabIndex = 3;
            btnReorderAlert.Text = "Reorder Alert";
            btnReorderAlert.UseVisualStyleBackColor = true;
            btnReorderAlert.Click += btnReorderAlert_Click;
            // 
            // btnReconcillation
            // 
            btnReconcillation.Location = new Point(792, 431);
            btnReconcillation.Name = "btnReconcillation";
            btnReconcillation.Size = new Size(170, 55);
            btnReconcillation.TabIndex = 4;
            btnReconcillation.Text = "Reconcillation";
            btnReconcillation.UseVisualStyleBackColor = true;
            btnReconcillation.Click += btnReconciliation_Click;
            // 
            // dtpReportDate
            // 
            dtpReportDate.Location = new Point(340, 552);
            dtpReportDate.Name = "dtpReportDate";
            dtpReportDate.Size = new Size(250, 27);
            dtpReportDate.TabIndex = 5;
            // 
            // ReportForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1009, 611);
            Controls.Add(dtpReportDate);
            Controls.Add(btnReconcillation);
            Controls.Add(btnReorderAlert);
            Controls.Add(btnTopSku);
            Controls.Add(btnPlatformSummary);
            Controls.Add(dgvReport);
            Name = "ReportForm";
            Text = "Report";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvReport;
        private Button btnPlatformSummary;
        private Button btnTopSku;
        private Button btnReorderAlert;
        private Button btnReconcillation;
        private DateTimePicker dtpReportDate;
    }
}