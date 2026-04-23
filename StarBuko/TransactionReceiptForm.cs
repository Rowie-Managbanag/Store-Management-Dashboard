using StarBuko.Data.Repositories;
using StarBuko.Services;
using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;

namespace StarBuko
{
    public partial class TransactionReceiptForm : Form
    {
        private readonly ReportService _reportService;
        private readonly ITransactionRepository _transactionRepository;
        private readonly IUserRepository _userRepository;
        private readonly IProductRepository _productRepository;
        private int _transactionId;

        public TransactionReceiptForm(int transactionId, ITransactionRepository transactionRepository,
            IUserRepository userRepository, IProductRepository productRepository)
        {
            InitializeComponent();
            _transactionId = transactionId;
            _transactionRepository = transactionRepository;
            _userRepository = userRepository;
            _productRepository = productRepository;
            _reportService = new ReportService(transactionRepository, userRepository, productRepository);
        }

        private async void TransactionReceiptForm_Load(object sender, EventArgs e)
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
                textBoxReceipt.Font = new Font("Courier New", 10, FontStyle.Regular);

                StringBuilder receipt = new StringBuilder();
                string line = new string('=', 40);

                receipt.AppendLine(line);
                receipt.AppendLine(CenterText("STARBUKO COFFEE SHOP", 40));
                receipt.AppendLine(CenterText("TRANSACTION RECEIPT", 40));
                receipt.AppendLine(line);
                receipt.AppendLine();

                receipt.AppendLine($"Receipt #: {firstRow["TransactionId"]}");
                receipt.AppendLine($"Date: {firstRow["TransactionDate"]}");
                receipt.AppendLine($"Cashier: {firstRow["CashierName"]}");
                receipt.AppendLine(new string('-', 40));
                receipt.AppendLine();

                receipt.AppendLine("ITEMS:");
                receipt.AppendLine(new string('-', 40));

                foreach (System.Data.DataRow row in table.Rows)
                {
                    string productName = row["ProductName"].ToString().Trim();
                    string size = row["Size"].ToString().Trim();
                    string quantity = row["Quantity"].ToString().Trim();
                    string unitPrice = row["UnitPrice"].ToString().Trim();
                    string totalPrice = row["TotalPrice"].ToString().Trim();

                    string itemLine = $"{productName} ({size})";
                    if (itemLine.Length > 38)
                        itemLine = itemLine.Substring(0, 35) + "...";
                    receipt.AppendLine(itemLine);

                    string qtyLine = $"  Qty: {quantity}";
                    string priceLine = $"{totalPrice}";
                    int spacing = 40 - qtyLine.Length - priceLine.Length;
                    receipt.AppendLine(qtyLine + new string(' ', spacing) + priceLine);
                    receipt.AppendLine();
                }

                receipt.AppendLine(new string('-', 40));
                receipt.AppendLine();

                string subtotalLabel = "Subtotal:";
                string subtotal = firstRow["TotalAmount"].ToString().Trim();
                int spacing2 = 40 - subtotalLabel.Length - subtotal.Length;
                receipt.AppendLine(subtotalLabel + new string(' ', spacing2) + subtotal);

                string tenderLabel = "Amount Tendered:";
                string tender = firstRow["AmountTendered"].ToString().Trim();
                spacing2 = 40 - tenderLabel.Length - tender.Length;
                receipt.AppendLine(tenderLabel + new string(' ', spacing2) + tender);

                receipt.AppendLine(new string('-', 40));

                string changeLabel = "CHANGE:";
                string change = firstRow["ChangeAmount"].ToString().Trim();
                spacing2 = 40 - changeLabel.Length - change.Length;
                receipt.AppendLine(changeLabel + new string(' ', spacing2) + change);

                receipt.AppendLine(line);
                receipt.AppendLine();

                receipt.AppendLine(CenterText("Thank you for your", 40));
                receipt.AppendLine(CenterText("purchase!", 40));
                receipt.AppendLine();
                receipt.AppendLine(CenterText("Please visit us again!", 40));
                receipt.AppendLine();
                receipt.AppendLine(line);

                textBoxReceipt.Text = receipt.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error");
            }
        }

        private string CenterText(string text, int width)
        {
            if (text.Length >= width)
                return text.Substring(0, width);

            int totalSpaces = width - text.Length;
            int leftSpaces = totalSpaces / 2;
            return new string(' ', leftSpaces) + text;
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