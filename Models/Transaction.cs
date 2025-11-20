using System.ComponentModel.DataAnnotations;

namespace volley_api.Models
{
    public class Transaction
    {
        [Key]
        public int transactionId { get; set; }
        public DateTime? createdAt { get; set; }
        public int transactionType { get; set; }
        public decimal? amount { get; set; }
        public string? details { get; set; }
    }
}
