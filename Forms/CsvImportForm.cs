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
using RetailPulse.Data;
using System.IO;
namespace RetailPulse.Forms
{
    public partial class CsvImportForm : Form
    {

        private readonly OrderRepository _orderRepo = new();
        private readonly ProductRepository _productRepo = new();
        private readonly StockMovementRepository _movementRepo = new();
        public CsvImportForm()
        {
            InitializeComponent();
        }
        
        private void ImportCsv(string filePath)
        {
            int imported = 0;
            int duplicates = 0;
            int rejected = 0;

            List<string> feeWarnings = new();

            string[] lines =
                File.ReadAllLines(filePath);

            for (int i = 1; i < lines.Length; i++)
            {
                try
                {
                    string[] cols =
                        lines[i].Split(',');

                    string orderId = cols[0].Trim();

                    //------------------------------------------------
                    // Duplicate Handling
                    //------------------------------------------------

                    if (_orderRepo.OrderExists(orderId))
                    {
                        duplicates++;
                        continue;
                    }

                    string platform = cols[1].Trim();

                    //------------------------------------------------
                    // Remove BSC Prefix
                    //------------------------------------------------

                    string csvSku =
                        cols[2].Trim();

                    string sku =
                        csvSku.StartsWith("BSC-")
                        ? csvSku.Substring(4)
                        : csvSku;

                    int quantity =
                        int.Parse(cols[3]);

                    decimal unitPrice =
                        decimal.Parse(cols[4]);

                    decimal discount =
                        decimal.Parse(cols[5]);

                    decimal deliveryFee =
                        decimal.Parse(cols[6]);

                    string status =
                        cols[7].Trim().ToLower();

                    int isCod =
                        int.Parse(cols[8]);

                    //------------------------------------------------
                    // IST → UTC
                    //------------------------------------------------

                    DateTime istTime =
                        DateTime.Parse(cols[9]);

                    DateTime utcTime =
                        istTime.AddHours(-5.5);

                    //------------------------------------------------
                    // Flags
                    //------------------------------------------------

                    int flags = 0;

                    if (isCod == 1)
                        flags |= 1;

                    //------------------------------------------------
                    // Delivery Fee Validation
                    //------------------------------------------------

                    decimal subtotal =
                        (unitPrice * quantity)
                        - discount;

                    decimal expectedFee =
                        subtotal >= 299
                        ? 0
                        : 40;

                    if (deliveryFee != expectedFee)
                    {
                        flags |= 4;

                        feeWarnings.Add(
                            $"Order {orderId} | Subtotal={subtotal} | CSV Fee={deliveryFee} | Expected={expectedFee}");
                    }

                    //------------------------------------------------
                    // Returned + Delivered Check
                    //------------------------------------------------

                    bool returned =
                        (flags & 2) == 2;

                    if (returned &&
                        status == "delivered")
                    {
                        rejected++;
                        continue;
                    }

                    Order order = new()
                    {
                        OrderId = orderId,
                        Platform = platform,
                        SKU = sku,
                        Quantity = quantity,
                        UnitPrice = unitPrice,
                        DiscountAmount = discount,
                        DeliveryFee = deliveryFee,
                        Status = status,
                        Flags = flags,
                        OrderedAt = utcTime
                    };

                    _orderRepo.AddOrder(order);

                    //------------------------------------------------
                    // Delivered Stock Logic
                    //------------------------------------------------

                    if (status == "delivered")
                    {
                        if (!_movementRepo.MovementExists(
                            orderId,
                            "outward"))
                        {
                            _movementRepo.AddOutwardMovement(
                                orderId,
                                sku,
                                quantity);

                            _productRepo.DeductStock(
                                sku,
                                quantity);
                        }
                    }

                    imported++;
                }
                catch
                {
                    rejected++;
                }
            }

            //----------------------------------------------------
            // Final Result
            //----------------------------------------------------

            string message =
                $"Import Complete\n\n" +
                $"Imported : {imported}\n" +
                $"Duplicates : {duplicates}\n" +
                $"Rejected : {rejected}";

            if (feeWarnings.Count > 0)
            {
                message +=
                    $"\n\nDelivery Fee Warnings:\n\n" +
                    string.Join("\n", feeWarnings);
            }

            MessageBox.Show(
                message,
                "CSV Import Result");
        }

        private void btnBrowse_Click(
    object sender,
    EventArgs e)
        {
            OpenFileDialog ofd = new();

            ofd.Filter =
                "CSV Files (*.csv)|*.csv";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtFilePath.Text =
                    ofd.FileName;
                LoadPreview(ofd.FileName);
            }
        }
        private void LoadPreview(string filePath)
        {
            DataTable dt = new DataTable();

            string[] lines = File.ReadAllLines(filePath);

            string[] headers = lines[0].Split(',');

            foreach (string header in headers)
            {
                dt.Columns.Add(header);
            }

            for (int i = 1; i < lines.Length; i++)
            {
                dt.Rows.Add(lines[i].Split(','));
            }

            dgvPreview.DataSource = dt;
        }
        private void btnImport_Click(
    object sender,
    EventArgs e)
        {
            if (!File.Exists(txtFilePath.Text))
            {
                MessageBox.Show(
                    "Select CSV File");

                return;
            }

            ImportCsv(txtFilePath.Text);
        }

    }
}
