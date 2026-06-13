using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;
using RetailPulse.Data;
using NpgsqlTypes;
namespace RetailPulse.Forms
{
    public partial class ReportForm : Form
    {

        private readonly ReportRepository _repo = new ReportRepository();
        public ReportForm()
        {
            InitializeComponent();
        }

        private void btnPlatformSummary_Click(
    object sender,
    EventArgs e)
        {
            string sql = @"
            SELECT
            platform,
            COUNT(*) AS total_orders
            FROM orders
            GROUP BY platform
            ORDER BY total_orders DESC";

            dgvReport.DataSource =
                _repo.ExecuteQuery(sql);
        }

        private void btnTopSku_Click(
    object sender,
    EventArgs e)
        {
            string sql = @"
            SELECT
            sku,
            SUM((unit_price * quantity) - discount_amount) AS net_revenue
            FROM orders
            GROUP BY sku
            ORDER BY net_revenue DESC
            LIMIT 5";

            dgvReport.DataSource =
                _repo.ExecuteQuery(sql);
        }

        private void btnReorderAlert_Click(
    object sender,
    EventArgs e)
        {
            string sql = @"
             SELECT
             sku,
             name,
             stock_quantity,
             reorder_level

             FROM products

             WHERE stock_quantity
             <= reorder_level

             ORDER BY stock_quantity";

            dgvReport.DataSource =
                _repo.ExecuteQuery(sql);
        }

        private void btnReconciliation_Click(
    object sender,
    EventArgs e)
        {
            string sql = @"
            SELECT *
            FROM get_reconciliation_summary(@date)";

            dgvReport.DataSource =
                _repo.ExecuteQuery(
                    sql,
                    new NpgsqlParameter(
                        "@date",
                        NpgsqlTypes.NpgsqlDbType.Date)
                    {
                        Value = dtpReportDate.Value.Date
                    });
        }


    }
}
