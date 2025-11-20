using Microsoft.AspNetCore.Mvc;
using volley_api.Models;
using volley_api.Services;

namespace volley_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionService _transactionService;
        public TransactionController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Transaction>>> GetTransactions()
        {
            var courses = await _transactionService.GetTransactions();
            return Ok(courses);
        }

        [HttpGet]
        [Route("list")]
        public async Task<ActionResult<IEnumerable<Transaction>>> GetTransactionsAll()
        {
            var courses = await _transactionService.GetTransactionsAll();
            return Ok(courses);
        }

        [HttpPost]
        public async Task<ActionResult<Transaction>> InsertTagAsync([FromBody] Transaction tag)
        {
            var courses = await _transactionService.InsertTransaction(tag);
            return Ok(courses);
        }

    }
}
