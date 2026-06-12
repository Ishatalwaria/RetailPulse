using RetailPulse.Data;
using RetailPulse.Models;
using System.Drawing;
namespace RetailPulse.Forms
{

    public partial class ProductForm : Form
    {
        private readonly ProductRepository _repo = new();

        public ProductForm()
        {
            InitializeComponent();
            
        }
        private void ProductForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            dgvProducts.DataSource = _repo.GetAllProducts();
            ApplyRowColors();
            dgvProducts.ClearSelection();
            dgvProducts.Refresh();

        }
        private void ApplyRowColors()
        {
            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                if (row.IsNewRow)
                    continue;

                int stock =
                    Convert.ToInt32(row.Cells["stock_quantity"].Value);

                int reorder =
                    Convert.ToInt32(row.Cells["reorder_level"].Value);

                if (stock == 0)
                {
                    row.DefaultCellStyle.BackColor = Color.Red;
                    row.DefaultCellStyle.SelectionBackColor = Color.Red;
                }
                else if (stock <= reorder)
                {
                    row.DefaultCellStyle.BackColor = Color.Orange;
                    row.DefaultCellStyle.SelectionBackColor = Color.Orange;
                }
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Product product = new Product
                {
                    SKU = txtSku.Text,
                    Name = txtName.Text,
                    Category = txtCategory.Text,
                    MRP = decimal.Parse(txtMrp.Text),
                    CostPrice = decimal.Parse(txtCostPrice.Text),
                    StockQuantity = int.Parse(txtStockQty.Text),
                    ReorderLevel = int.Parse(txtReorderLevel.Text),
                    IsActive = chkActive.Checked
                };

                _repo.AddProduct(product);

                MessageBox.Show("Product Added Successfully");

                LoadProducts();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvProducts.Rows[e.RowIndex];

            txtSku.Text = row.Cells["sku"].Value?.ToString();
            txtName.Text = row.Cells["name"].Value?.ToString();
            txtCategory.Text = row.Cells["category"].Value?.ToString();
            txtMrp.Text = row.Cells["mrp"].Value?.ToString();
            txtCostPrice.Text = row.Cells["cost_price"].Value?.ToString();
            txtStockQty.Text = row.Cells["stock_quantity"].Value?.ToString();
            txtReorderLevel.Text = row.Cells["reorder_level"].Value?.ToString();

            chkActive.Checked =
                Convert.ToBoolean(row.Cells["is_active"].Value);
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                // Deactivation Guard
                if (!chkActive.Checked)
                {
                    var pendingOrders =
                        _repo.GetPendingOrdersForSku(txtSku.Text);

                    if (pendingOrders.Count > 0)
                    {
                        string message =
                            $"Cannot deactivate product.\n\n" +
                            $"Pending/Processing Orders Count: {pendingOrders.Count}\n\n" +
                            $"Order IDs:\n" +
                            string.Join("\n", pendingOrders);

                        MessageBox.Show(
                            message,
                            "Deactivation Blocked",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }
                }

                Product product = new Product
                {
                    SKU = txtSku.Text,
                    Name = txtName.Text,
                    Category = txtCategory.Text,
                    MRP = decimal.Parse(txtMrp.Text),
                    CostPrice = decimal.Parse(txtCostPrice.Text),
                    StockQuantity = int.Parse(txtStockQty.Text),
                    ReorderLevel = int.Parse(txtReorderLevel.Text),
                    IsActive = chkActive.Checked
                };

                _repo.UpdateProduct(product);

                LoadProducts();
                ClearFields();

                MessageBox.Show(
                    "Product Updated Successfully",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        //private void btnUpdate_Click(object sender, EventArgs e)
        //{
        //    Product product = new Product
        //    {
        //        SKU = txtSku.Text,
        //        Name = txtName.Text,
        //        Category = txtCategory.Text,
        //        MRP = decimal.Parse(txtMrp.Text),
        //        CostPrice = decimal.Parse(txtCostPrice.Text),
        //        StockQuantity = int.Parse(txtStockQty.Text),
        //        ReorderLevel = int.Parse(txtReorderLevel.Text),
        //        IsActive = chkActive.Checked
        //    };

        //    _repo.UpdateProduct(product);

        //    LoadProducts();
        //    ClearFields();

        //    MessageBox.Show("Updated Successfully");
        //}
        private void btnDelete_Click(object sender, EventArgs e)
        {
            _repo.DeleteProduct(txtSku.Text);

            LoadProducts();
            ClearFields();

            MessageBox.Show("Deleted Successfully");
        }
        private void ClearFields()
        {
            txtSku.Clear();
            txtName.Clear();
            txtCategory.Clear();
            txtMrp.Clear();
            txtCostPrice.Clear();
            txtStockQty.Clear();
            txtReorderLevel.Clear();

            chkActive.Checked = true;

        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProducts();
            ClearFields();
        }
    }
}