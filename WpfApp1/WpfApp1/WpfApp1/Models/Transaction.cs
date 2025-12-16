using System;

namespace WpfApp1.Models
{
    public class Transaction
    {
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; }
        public DateTime Date { get; set; }
        public bool IsIncome { get; set; }

        public Transaction()
        {
            Date = DateTime.Now;
        }

        public Transaction(string name, decimal amount, string category, DateTime date)
        {
            Name = name;
            Amount = Math.Abs(amount);
            Category = category;
            Date = date;
            IsIncome = amount > 0;
        }

        public override string ToString()
        {
            return $"{Date:dd.MM.yyyy} - {Name} ({Category}): {Amount:C}";
        }
    }
}
