using StarBuko.Data.Repositories;
using StarBuko.Services;
using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace StarBuko
{
    public partial class ReceiptReportForm : Form
    {
        private readonly ReportService _reportService;
        private readonly ITransactionRepository _transactionRepository;
        private readonly IUserRepository _userRepository;
        private readonly IProductRepository _productRepository;
        private int _transactionId;

        public ReceiptReportForm(int transactionId, ITransactionRepository transactionRepository,
            IUserRepository userRepository, IProductRepository productRepository)
        {
            InitializeComponent();
            _transactionId = transactionId;
            _transactionRepository = transactionRepository;
            _userRepository = userRepository;
            _productRepository = productRepository;
            _reportService = new ReportService(transactionRepository, userRepository, productRepository);
        }

        private async void ReceiptReportForm_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadReceipt();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading receipt: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async System.Threading.Tasks.Task LoadReceipt()
        {
            try
            {
                var dataSet = await _reportService.GenerateTransactionReceiptDataSetAsync(_transactionId);
                var table = dataSet.Tables[0];

                if (table.Rows.Count == 0)
                {
                    MessageBox.Show("No transaction data found.", "Information");
                    return;
                }

                var firstRow = table.Rows[0];

                textBoxReceipt.Clear();
                textBoxReceipt.AppendText("========================================\n");
                textBoxReceipt.AppendText("      STARBUKO TRANSACTION RECEIPT\n");
                textBoxReceipt.AppendText("========================================\n");
                textBoxReceipt.AppendText($"Transaction ID: {firstRow["TransactionId"]}\n");
                textBoxReceipt.AppendText($"Date/Time: {firstRow["TransactionDate"]}\n");
                textBoxReceipt.AppendText($"Cashier: {firstRow["CashierName"]}\n");
                textBoxReceipt.AppendText("----------------------------------------\n");
                textBoxReceipt.AppendText("Items:\n");

                foreach (System.Data.DataRow row in table.Rows)
                {
                    textBoxReceipt.AppendText($"{row["ProductName"]} x {row["Quantity"]}: {row["LineTotal"]}\n");
                }

                textBoxReceipt.AppendText("----------------------------------------\n");
                textBoxReceipt.AppendText($"TOTAL: {firstRow["TotalAmount"]}\n");
                textBoxReceipt.AppendText($"TENDERED: {firstRow["AmountTendered"]}\n");
                textBoxReceipt.AppendText($"CHANGE: {firstRow["ChangeAmount"]}\n");
                textBoxReceipt.AppendText("========================================\n");
                textBoxReceipt.AppendText("       Thank you for your purchase!\n");
                textBoxReceipt.AppendText("========================================\n");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error");
            }
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                PrintDocument pd = new PrintDocument();
                pd.PrintPage += (s, evt) =>
                {
                    string[] lines = textBoxReceipt.Text.Split('\n');
                    float yPosition = 10;
                    float lineHeight = 15;

                    foreach (string line in lines)
                    {
                        evt.Graphics.DrawString(line, new Font("Courier New", 9),
                            Brushes.Black, 10, yPosition);
                        yPosition += lineHeight;

                        if (yPosition > evt.MarginBounds.Height)
                        {
                            evt.HasMorePages = true;
                            yPosition = 10;
                        }
                    }
                    evt.HasMorePages = false;
                };

                PrintDialog printDialog = new PrintDialog();
                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    pd.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Print error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
