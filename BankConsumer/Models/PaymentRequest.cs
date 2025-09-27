namespace BankConsumer.Models
{
    public class PaymentRequest
    {
        public int? Id { get; set; }
        public int? MasterId { get; set; }
        public string? NominalAccount { get; set; }
        public string? CostCenter { get; set; }
        public double? Amount { get; set; }
    }
}
