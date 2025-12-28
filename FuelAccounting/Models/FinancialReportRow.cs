namespace FuelAccounting.Models
{
    public class FinancialReportRow
    {
        public string Type { get; set; }
        public string FuelType { get; set; }
        public double Quantity { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
    }
}
