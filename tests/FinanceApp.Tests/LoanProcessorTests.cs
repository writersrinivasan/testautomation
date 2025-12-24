using Xunit;
using FinanceApp.Core.Models;
using FinanceApp.Core.Services;

namespace FinanceApp.Tests
{
    public class LoanProcessorTests
    {
        private readonly LoanProcessor _processor;

        public LoanProcessorTests()
        {
            _processor = new LoanProcessor();
        }

        [Fact]
        public void Should_Reject_When_CreditScore_Is_Low()
        {
            // Arrange
            var application = new LoanApplication
            {
                ApplicantName = "John Doe",
                CreditScore = 500,
                AnnualIncome = 50000,
                LoanAmount = 10000
            };

            // Act
            var result = _processor.MakeDecision(application);

            // Assert
            Assert.False(result.IsApproved);
            Assert.Equal("Credit score too low.", result.Reason);
        }

        [Fact]
        public void Should_Reject_When_LoanAmount_Is_Too_High_For_Income()
        {
            // Arrange
            var application = new LoanApplication
            {
                ApplicantName = "Jane Doe",
                CreditScore = 750,
                AnnualIncome = 40000, // 50% is 20,000
                LoanAmount = 25000    // > 20,000
            };

            // Act
            var result = _processor.MakeDecision(application);

            // Assert
            Assert.False(result.IsApproved);
            Assert.Equal("Loan amount too high regarding annual income.", result.Reason);
        }

        [Theory]
        [InlineData(800, 3.5)] // High credit score
        [InlineData(750, 5.0)] // Medium
        [InlineData(700, 5.0)] // Medium boundary
        [InlineData(650, 6.5)] // Low but acceptable
        public void Should_Approve_With_Correct_InterestRate(int creditScore, decimal expectedRate)
        {
            // Arrange
            var application = new LoanApplication
            {
                ApplicantName = "Test User",
                CreditScore = creditScore,
                AnnualIncome = 100000,
                LoanAmount = 10000
            };

            // Act
            var result = _processor.MakeDecision(application);

            // Assert
            Assert.True(result.IsApproved);
            Assert.Equal(expectedRate, result.InterestRate);
            Assert.Equal("Approved.", result.Reason);
        }
        
        [Fact]
        public void Should_Reject_HighDTI_Even_If_CreditScore_Is_Perfect()
        {
             // Arrange
            var application = new LoanApplication
            {
                ApplicantName = "Rich But Risky",
                CreditScore = 850,
                AnnualIncome = 100000,
                LoanAmount = 60000 
            };

            // Act
            var result = _processor.MakeDecision(application);

            // Assert
            Assert.False(result.IsApproved);
             Assert.Equal("Loan amount too high regarding annual income.", result.Reason);
        }
    }
}
