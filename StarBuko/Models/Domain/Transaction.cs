using System;
using System.Collections.Generic;

namespace StarBuko.Models.Domain
{
    public class Transaction
    {
        public int TransactionId { get; set; }
        public int UserId { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal AmountTendered { get; set; }
        public decimal ChangeAmount { get; set; }
        public List<TransactionItem> Items { get; set; } = new List<TransactionItem>();
    }
}