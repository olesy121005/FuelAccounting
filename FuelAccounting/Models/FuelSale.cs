using System.ComponentModel.DataAnnotations;

namespace FuelAccounting.Models
{
    public class FuelSale
    {
        public int Id { get; set; }

        [Required]
        public string FuelType { get; set; }

        public double Quantity { get; set; }
        public decimal PricePerLiter { get; set; }
        public decimal Revenue { get; set; }
        public DateTime SaleTime { get; set; }
    }
}
