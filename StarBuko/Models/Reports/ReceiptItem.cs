namespace StarBuko.Models.Reports
{
    public class ReceiptItem
    {
        public string TransactionId { get; set; }
        public string TransactionDate { get; set; }
        public string CashierName { get; set; }
        public string ProductName { get; set; }
        public string Size { get; set; }
        public string Quantity { get; set; }
        public string UnitPrice { get; set; }
        public string TotalPrice { get; set; }
        public string TotalAmount { get; set; }
        public string AmountTendered { get; set; }
        public string ChangeAmount { get; set; }
    }
}
