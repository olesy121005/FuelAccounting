using System.ComponentModel.DataAnnotations;

namespace FuelAccounting.Models
{
    public class FuelReceipt
    {
        public int Id { get; set; }

        [Required]
        public string FuelType { get; set; }

        [Required]
        public string Supplier { get; set; }

        public double Quantity { get; set; }
        public decimal PricePerLiter { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime ReceiptDate { get; set; }
    }
}
