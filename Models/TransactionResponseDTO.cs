namespace volley_api.Models
{
    public class TransactionResponseDTO
    {
        public decimal? currentAmount { get; set; }
        public decimal? ingresos { get; set; }
        public decimal? gastos { get; set; }
        public IEnumerable<Transaction>? transactions { get; set; }
    }
}
