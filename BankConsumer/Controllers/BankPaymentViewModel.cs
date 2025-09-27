namespace BankConsumer.Controllers
{
    public class BankPaymentViewModel
    {
        public List<VMDropdown> CostCenters { get; set; } = new List<VMDropdown>();
        public List<VMDropdown> Accounts { get;  set; } = new List<VMDropdown>();
        public List<VMDropdown> PaymentModes { get;  set; } = new List<VMDropdown>();
    }
    public class VMDropdown
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Type { get; set; }
    }
}