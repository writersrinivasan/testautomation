namespace FinanceApp.Core.Models
{
    public class LoanDecision
    {
        public bool IsApproved { get; set; }
        public decimal InterestRate { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}
