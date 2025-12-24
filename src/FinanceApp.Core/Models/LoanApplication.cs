namespace FinanceApp.Core.Models
{
    public class LoanApplication
    {
        public int Id { get; set; }
        public string ApplicantName { get; set; } = string.Empty;
        public int CreditScore { get; set; }
        public decimal AnnualIncome { get; set; }
        public decimal LoanAmount { get; set; }
    }
}
