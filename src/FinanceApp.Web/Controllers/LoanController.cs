using FinanceApp.Core.Models;
using FinanceApp.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinanceApp.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoanController : ControllerBase
    {
        private readonly ILoanProcessor _loanProcessor;

        public LoanController(ILoanProcessor loanProcessor)
        {
            _loanProcessor = loanProcessor;
        }

        [HttpPost("apply")]
        public ActionResult<LoanDecision> Apply([FromBody] LoanApplication application)
        {
            if (application == null)
            {
                return BadRequest("Invalid loan application.");
            }

            var decision = _loanProcessor.MakeDecision(application);
            return Ok(decision);
        }
    }
}
