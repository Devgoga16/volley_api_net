using Azure;
using Microsoft.EntityFrameworkCore;
using volley_api.Data;
using volley_api.Models;

namespace volley_api.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly AppDbContext _context;

        public TransactionService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Transaction>> GetTransactions()
        {
            try
            {
                return await _context.Transactions
                    .OrderByDescending(t => t.createdAt)
                    .ThenByDescending(t => t.transactionId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<TransactionResponseDTO> GetTransactionsAll()
        {
            try
            {
                TransactionResponseDTO response = new TransactionResponseDTO();

                response.transactions = await _context.Transactions
                    .Where(t => t.createdAt != null)
                    .OrderByDescending(t => t.createdAt)
                    .ThenByDescending(t => t.transactionId)
                    .ToListAsync();

                response.currentAmount =
                    response.transactions
                    .Where(t => t.transactionType == 1)
                    .Sum(t => t.amount ?? 0)
                                                            -
                    response.transactions
                    .Where(t => t.transactionType == 2)
                    .Sum(t => t.amount ?? 0);

                response.ingresos = response.transactions
                    .Where(t => t.transactionType == 1)
                    .Sum(t => t.amount ?? 0);

                response.gastos = response.transactions
                    .Where(t => t.transactionType == 2)
                    .Sum(t => t.amount ?? 0);

                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Transaction> InsertTransaction(Transaction transaction)
        {
            try
            {
                _context.Transactions.Add(transaction);
                await _context.SaveChangesAsync();
                return transaction;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
