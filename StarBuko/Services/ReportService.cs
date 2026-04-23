using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using StarBuko.Data.Repositories;
using StarBuko.Models.Domain;
using StarBuko.Models.Reports;

namespace StarBuko.Services
{
    public class ReportService
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IUserRepository _userRepository;
        private readonly IProductRepository _productRepository;

        public ReportService(ITransactionRepository transactionRepository, IUserRepository userRepository, IProductRepository productRepository)
        {
            _transactionRepository = transactionRepository;
            _userRepository = userRepository;
            _productRepository = productRepository;
        }

        public async Task<DataSet> GenerateTransactionReceiptDataSetAsync(int transactionId)
        {
            var transaction = await _transactionRepository.GetTransactionByIdAsync(transactionId);
            if (transaction == null)
                throw new Exception($"Transaction with ID {transactionId} not found.");

            var user = await _userRepository.GetUserByIdAsync(transaction.UserId);
            var cashierName = user?.FullName ?? "Unknown";

            var transactionItems = await _transactionRepository.GetTransactionItemsAsync(transactionId);

            var receiptItems = new List<ReceiptItem>();

            foreach (var item in transactionItems)
            {
                var product = await _productRepository.GetProductByIdAsync(item.ProductId);
                var productName = product?.ProductName ?? "Unknown Product";

                receiptItems.Add(new ReceiptItem
                {
                    TransactionId = transaction.TransactionId.ToString(),
                    TransactionDate = transaction.TransactionDate.ToString("dd/MM/yyyy HH:mm:ss"),
                    CashierName = cashierName,
                    ProductName = productName,
                    Size = item.Size,
                    Quantity = item.Quantity.ToString(),
                    UnitPrice = "₱ " + item.UnitPrice.ToString("N2"),
                    TotalPrice = "₱ " + item.TotalPrice.ToString("N2"),
                    TotalAmount = "₱ " + transaction.TotalAmount.ToString("N2"),
                    AmountTendered = "₱ " + transaction.AmountTendered.ToString("N2"),
                    ChangeAmount = "₱ " + transaction.ChangeAmount.ToString("N2")
                });
            }

            var dataSet = new DataSet();
            var dataTable = new DataTable("ReceiptItems");

            dataTable.Columns.Add("TransactionId", typeof(string));
            dataTable.Columns.Add("TransactionDate", typeof(string));
            dataTable.Columns.Add("CashierName", typeof(string));
            dataTable.Columns.Add("ProductName", typeof(string));
            dataTable.Columns.Add("Size", typeof(string));
            dataTable.Columns.Add("Quantity", typeof(string));
            dataTable.Columns.Add("UnitPrice", typeof(string));
            dataTable.Columns.Add("TotalPrice", typeof(string));
            dataTable.Columns.Add("TotalAmount", typeof(string));
            dataTable.Columns.Add("AmountTendered", typeof(string));
            dataTable.Columns.Add("ChangeAmount", typeof(string));

            foreach (var item in receiptItems)
            {
                dataTable.Rows.Add(
                    item.TransactionId,
                    item.TransactionDate,
                    item.CashierName,
                    item.ProductName,
                    item.Size,
                    item.Quantity,
                    item.UnitPrice,
                    item.TotalPrice,
                    item.TotalAmount,
                    item.AmountTendered,
                    item.ChangeAmount
                );
            }

            dataSet.Tables.Add(dataTable);
            return dataSet;
        }

        public async Task<DataSet> GenerateAllOrdersDataSetAsync()
        {
            var allTransactions = await _transactionRepository.GetAllTransactionsAsync();

            var orderItems = new List<AllOrderItem>();

            foreach (var transaction in allTransactions.OrderBy(t => t.TransactionId))
            {
                var user = await _userRepository.GetUserByIdAsync(transaction.UserId);
                var cashierName = user?.FullName ?? "Unknown";

                var transactionItems = await _transactionRepository.GetTransactionItemsAsync(transaction.TransactionId);
                var itemCount = transactionItems.Count;

                orderItems.Add(new AllOrderItem
                {
                    TransactionId = transaction.TransactionId.ToString(),
                    TransactionDate = transaction.TransactionDate.ToString("dd/MM/yyyy HH:mm:ss"),
                    CashierName = cashierName,
                    ItemCount = itemCount.ToString(),
                    TotalAmount = "₱ " + transaction.TotalAmount.ToString("N2"),
                    AmountTendered = "₱ " + transaction.AmountTendered.ToString("N2"),
                    ChangeAmount = "₱ " + transaction.ChangeAmount.ToString("N2")
                });
            }

            var dataSet = new DataSet();
            var dataTable = new DataTable("AllOrders");

            dataTable.Columns.Add("TransactionId", typeof(string));
            dataTable.Columns.Add("TransactionDate", typeof(string));
            dataTable.Columns.Add("CashierName", typeof(string));
            dataTable.Columns.Add("ItemCount", typeof(string));
            dataTable.Columns.Add("TotalAmount", typeof(string));
            dataTable.Columns.Add("AmountTendered", typeof(string));
            dataTable.Columns.Add("ChangeAmount", typeof(string));

            foreach (var item in orderItems)
            {
                dataTable.Rows.Add(
                    item.TransactionId,
                    item.TransactionDate,
                    item.CashierName,
                    item.ItemCount,
                    item.TotalAmount,
                    item.AmountTendered,
                    item.ChangeAmount
                );
            }

            dataSet.Tables.Add(dataTable);
            return dataSet;
        }

        public string GetReportPath(string reportName)
        {
            var appPath = AppDomain.CurrentDomain.BaseDirectory;
            var reportPath = Path.Combine(appPath, "Reports", reportName);
            return reportPath;
        }
    }
}
