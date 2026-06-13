using RetailPulse.Data;
using RetailPulse.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RetailPulse.Forms
{
    public partial class OrderForm : Form
    {
        public OrderForm()
        {
            InitializeComponent();

            cmbPlatform.Items.AddRange(
            [
                "blinkit",
                "zepto",
                "shopify",
                "instamart",
                "bbNow"
            ]);

            cmbStatus.Items.AddRange(
            [
                "pending",
                "processing",
                "delivered",
                "cancelled"
            ]);


            LoadOrders();
            dgvOrders.CellClick += dgvOrders_CellClick;
        }
        private readonly OrderRepository _orderRepo = new();
        private readonly ProductRepository _productRepo = new();
        private readonly StockMovementRepository _movementRepo = new();

        private int BuildFlags()
        {
            int flags = 0;

            if (chkCOD.Checked)
                flags |= 1;

            if (chkReturned.Checked)
                flags |= 2;

            if (chkPartialDelivery.Checked)
                flags |= 4;

            return flags;
        }


        private void btnAdd_Click(
    object sender,
    EventArgs e)
        {
            int flags = BuildFlags();

            bool returned =
                (flags & 2) == 2;

            if (returned &&
                cmbStatus.Text == "delivered")
            {
                MessageBox.Show(
                    "Returned order cannot have Delivered status");

                return;
            }

            Order order = new()
            {
                OrderId = txtOrderId.Text,
                Platform = cmbPlatform.Text,
                SKU = txtSku.Text,
                Quantity = int.Parse(txtQty.Text),
                UnitPrice = decimal.Parse(txtUnitPrice.Text),
                DiscountAmount =
                    decimal.Parse(txtDiscount.Text),
                DeliveryFee =
                    decimal.Parse(txtDeliveryFee.Text),
                Status = cmbStatus.Text,
                Flags = flags,
                OrderedAt = dtpOrderedAt.Value
            };

            _orderRepo.AddOrder(order);

            // Delivered -> deduct stock
            if (order.Status == "delivered")
            {
                if (!_movementRepo.MovementExists(
                    order.OrderId,
                    "outward"))
                {
                    _movementRepo.AddOutwardMovement(
                    order.OrderId,
                    order.SKU,
                    order.Quantity);

                    _productRepo.DeductStock(
                        order.SKU,
                        order.Quantity);
                }
            }

            // Returned -> restore stock
            if (returned)
            {
                if (!_movementRepo.MovementExists(
                    order.OrderId,
                    "return"))
                {
                    _movementRepo.AddReturnMovement(
                     order.OrderId,
                     order.SKU,
                     order.Quantity);

                    _productRepo.RestoreStock(
                        order.SKU,
                        order.Quantity);
                }
            }

            LoadOrders();
            ClearFields();
            MessageBox.Show("Order Added");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOrderId.Text))
            {
                MessageBox.Show("Select an order first");
                return;
            }

            int flags = BuildFlags();

            bool returned = (flags & 2) == 2;

            if (returned &&
                cmbStatus.Text == "delivered")
            {
                MessageBox.Show(
                    "Returned order cannot have Delivered status");

                return;
            }

            Order oldOrder =
                _orderRepo.GetOrderById(txtOrderId.Text);

            if (oldOrder == null)
            {
                MessageBox.Show("Order not found.");
                return;
            }

            Order order = new Order
            {
                OrderId = txtOrderId.Text,
                Platform = cmbPlatform.Text,
                SKU = txtSku.Text,
                Quantity = int.Parse(txtQty.Text),
                UnitPrice = decimal.Parse(txtUnitPrice.Text),
                DiscountAmount =
                    decimal.Parse(txtDiscount.Text),
                DeliveryFee =
                    decimal.Parse(txtDeliveryFee.Text),
                Status = cmbStatus.Text,
                Flags = flags,
                OrderedAt = dtpOrderedAt.Value
            };

            _orderRepo.UpdateOrder(order);

            // Status changed to Delivered
            if (oldOrder.Status != "delivered" &&
                order.Status == "delivered")
            {
                if (!_movementRepo.MovementExists(
                    order.OrderId,
                    "outward"))
                {
                    _movementRepo.AddOutwardMovement(
                        order.OrderId,
                        order.SKU,
                        order.Quantity);

                    _productRepo.DeductStock(
                        order.SKU,
                        order.Quantity);
                }
            }

            // Returned flag changed from false to true
            bool oldReturned =
                (oldOrder.Flags & 2) == 2;

            bool newReturned =
                (order.Flags & 2) == 2;

            if (!oldReturned && newReturned)
            {
                if (!_movementRepo.MovementExists(
                    order.OrderId,
                    "return"))
                {
                    _movementRepo.AddReturnMovement(
                        order.OrderId,
                        order.SKU,
                        order.Quantity);

                    _productRepo.RestoreStock(
                        order.SKU,
                        order.Quantity);
                }
            }

            LoadOrders();
            ClearFields();

            MessageBox.Show("Order Updated Successfully");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOrderId.Text))
            {
                MessageBox.Show("Select an order first");
                return;
            }

            DialogResult result =
                MessageBox.Show(
                    "Delete this order?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _orderRepo.DeleteOrder(txtOrderId.Text);

                LoadOrders();
                ClearFields();

                MessageBox.Show("Order Deleted Successfully");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOrders();
            ClearFields();
        }

        private void ClearFields()
        {
            txtOrderId.Clear();
            txtSku.Clear();
            txtQty.Clear();
            txtUnitPrice.Clear();
            txtDiscount.Clear();
            txtDeliveryFee.Clear();

            cmbPlatform.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;

            chkCOD.Checked = false;
            chkReturned.Checked = false;
            chkPartialDelivery.Checked = false;

            dtpOrderedAt.Value = DateTime.Now;
        }

        private void LoadOrders()
        {
            dgvOrders.DataSource = null;
            dgvOrders.DataSource = _orderRepo.GetAllOrders();
        }

        private void dgvOrders_CellClick(
    object? sender,
    DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dgvOrders.Rows[e.RowIndex];

            txtOrderId.Text = row.Cells["order_id"].Value?.ToString();
            txtSku.Text = row.Cells["sku"].Value?.ToString();
            txtQty.Text = row.Cells["quantity"].Value?.ToString();
            txtUnitPrice.Text = row.Cells["unit_price"].Value?.ToString();
            txtDiscount.Text = row.Cells["discount_amount"].Value?.ToString();
            txtDeliveryFee.Text = row.Cells["delivery_fee"].Value?.ToString();

            cmbPlatform.Text = row.Cells["platform"].Value?.ToString();
            cmbStatus.Text = row.Cells["status"].Value?.ToString();
        }
    }
}
