using RetailPulse.Forms;

namespace RetailPulse
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnproducts_Click(object sender, EventArgs e)
        {
            ProductForm productForm = new ProductForm();
            productForm.ShowDialog();
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            OrderForm orderForm = new OrderForm();
            orderForm.ShowDialog();
        }
        private void btnCsvImport_Click(object sender,EventArgs e)
        {
            CsvImportForm CsvForm = new();

            CsvForm.ShowDialog();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            ReportForm form = new();

            form.ShowDialog();
        }
    }
}