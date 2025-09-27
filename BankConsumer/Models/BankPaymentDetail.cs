namespace BankConsumer.Models
{
    public class BankPaymentDetail
    {
        public int? Id { get; set; }
        public int MasterId { get; set; }
        public int? CostCenter { get; set; } 
        public string Details { get; set; }
        public int? NominalAccount { get; set; }
        public decimal Amount { get; set; }

        
    }
}


