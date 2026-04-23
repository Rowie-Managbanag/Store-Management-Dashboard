using StarBuko.Data.Repositories;
using StarBuko.Services;
using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;

namespace StarBuko
{
    public partial class AllOrdersReportForm : Form
    {
        private readonly ReportService _reportService;
        private readonly IProductRepository _productRepository;
        private readonly IUserRepository _userRepository;
        private readonly ITransactionRepository _transactionRepository;

        public AllOrdersReportForm(IProductRepository productRepository, 
            IUserRepository userRepository, ITransactionRepository transactionRepository)
        {
            InitializeComponent();
            _productRepository = productRepository;
            _userRepository = userRepository;
            _transactionRepository = transactionRepository;
            _reportService = new ReportService(transactionRepository, userRepository, productRepository);
        }

        private async void AllOrdersReportForm_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async System.Threading.Tasks.Task LoadReport()
        {
            try
            {
                var dataSet = await _reportService.GenerateAllOrdersDataSetAsync();
                var table = dataSet.Tables[0];

                textBoxReport.Clear();
                textBoxReport.Font = new Font("Courier New", 10, FontStyle.Regular);

                StringBuilder report = new StringBuilder();
                string line = new string('=', 55);
                string divider = new string('-', 55);

                report.AppendLine(line);
                report.AppendLine(CenterText("STARBUKO COFFEE SHOP", 55));
                report.AppendLine(CenterText("ALL ORDERS REPORT", 55));
                report.AppendLine(line);
                report.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                report.AppendLine(line);
                report.AppendLine();

                report.AppendLine("Transaction ID    Date/Time              Total Amount");
                report.AppendLine(divider);

                decimal grandTotal = 0;
                int transactionCount = 0;

                foreach (System.Data.DataRow row in table.Rows)
                {
                    string transactionId = row["TransactionId"].ToString().Trim();
                    string transactionDate = row["TransactionDate"].ToString().Trim();
                    string totalAmount = row["TotalAmount"].ToString().Trim();

                    string txnId = transactionId.PadRight(6);

                    if (transactionDate.Length > 19)
                        transactionDate = transactionDate.Substring(0, 19);

                    string dateCol = transactionDate.PadRight(21);

                    report.AppendLine($"{txnId}  {dateCol}  {totalAmount}");

                    string cleanAmount = totalAmount.Replace("₱", "").Trim();
                    if (decimal.TryParse(cleanAmount, out decimal amount))
                    {
                        grandTotal += amount;
                        transactionCount++;
                    }
                }

                report.AppendLine(divider);
                report.AppendLine();
                report.AppendLine("SUMMARY:");
                report.AppendLine(divider);
                report.AppendLine($"Total Transactions: {transactionCount}");
                report.AppendLine();
                report.AppendLine("GRAND TOTAL (TALLY):");
                report.AppendLine(new string('=', 55));

                string grandTotalLine = $"₱ {grandTotal:N2}";
                report.AppendLine(CenterText(grandTotalLine, 55));

                report.AppendLine(new string('=', 55));
                report.AppendLine();
                report.AppendLine(CenterText("End of Report", 55));
                report.AppendLine(line);

                textBoxReport.Text = report.ToString();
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
                    string[] lines = textBoxReport.Text.Split('\n');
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
