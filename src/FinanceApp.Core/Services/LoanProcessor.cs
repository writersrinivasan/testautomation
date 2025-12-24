using FinanceApp.Core.Models;

namespace FinanceApp.Core.Services
{
    public interface ILoanProcessor
    {
        LoanDecision MakeDecision(LoanApplication application);
    }

    public class LoanProcessor : ILoanProcessor
    {
        public LoanDecision MakeDecision(LoanApplication application)
        {
            // Rule 1: Reject if Credit Score is too low
            if (application.CreditScore < 600)
            {
                return new LoanDecision 
                { 
                    IsApproved = false, 
                    Reason = "Credit score too low." 
                };
            }

            // Rule 2: Reject if Loan Amount is too high relative to Income (DTI)
            // Assuming simplified logic: Loan Amount shouldn't exceed 50% of Annual Income
            if (application.LoanAmount > (application.AnnualIncome * 0.5m))
            {
                return new LoanDecision 
                { 
                    IsApproved = false, 
                    Reason = "Loan amount too high regarding annual income." 
                };
            }

            // Rule 3: Determine Interest Rate based on Credit Score
            decimal interestRate;
            if (application.CreditScore >= 800)
                interestRate = 3.5m;
            else if (application.CreditScore >= 700)
                interestRate = 5.0m;
            else
                interestRate = 6.5m;

            return new LoanDecision
            {
                IsApproved = true,
                InterestRate = interestRate,
                Reason = "Approved."
            };
        }
    }
}
