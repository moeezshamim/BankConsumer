using BankConsumer.Controllers;
using System.ComponentModel.DataAnnotations;

namespace BankConsumer.Models
{
    public class BankPaymentModel
    {
        public int Id { get; set; }
        public string? VoucherNo { get; set; }
        public int? BankAccount { get; set; }
        public string? BankAccountName { get; set; }
        public int? CostCenter { get; set; }
        public string? CostCenterName { get; set; }
        [DataType(DataType.Date)]
        public DateTime? JournalDate { get; set; }
        public int? PaymentMode { get; set; }
        public string? RefNo { get; set; }
        public decimal? TotalAmount { get; set; }
     
        public string? Details { get; set; }
        public List<BankPaymentDetail> Banks { get; set; } = new List<BankPaymentDetail>();


        public BankPaymentViewModel Dropdowns { get; set; } = new BankPaymentViewModel();
    }
}
