using FuelAccounting.Data;
using FuelAccounting.Models;
using Microsoft.AspNetCore.Mvc;

namespace FuelAccounting.Controllers
{
    public class FuelReceiptController : Controller
    {
        private readonly AppDbContext _context;

        public FuelReceiptController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.FuelReceipts.ToList());
        }

        [HttpPost]
        public IActionResult Add(FuelReceipt receipt)
        {
            receipt.TotalAmount = receipt.PricePerLiter * (decimal)receipt.Quantity;
            receipt.ReceiptDate = DateTime.Now;

            _context.FuelReceipts.Add(receipt);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
