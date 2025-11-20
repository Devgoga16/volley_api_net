using volley_api.Models;

namespace volley_api.Services
{
    public interface ITransactionService
    {
        public Task<IEnumerable<Transaction>> GetTransactions();
        public Task<TransactionResponseDTO> GetTransactionsAll();
        public Task<Transaction> InsertTransaction(Transaction transaction);
    }
}
