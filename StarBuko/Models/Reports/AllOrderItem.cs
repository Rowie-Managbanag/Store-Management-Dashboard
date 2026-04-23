namespace StarBuko.Models.Reports
{
    public class AllOrderItem
    {
        public string TransactionId { get; set; }
        public string TransactionDate { get; set; }
        public string CashierName { get; set; }
        public string ItemCount { get; set; }
        public string TotalAmount { get; set; }
        public string AmountTendered { get; set; }
        public string ChangeAmount { get; set; }
    }
}
