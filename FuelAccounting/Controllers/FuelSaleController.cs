using FuelAccounting.Data;
using FuelAccounting.Models;
using Microsoft.AspNetCore.Mvc;

namespace FuelAccounting.Controllers
{
    public class FuelSaleController : Controller
    {
        private readonly AppDbContext _context;

        public FuelSaleController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.FuelSales.ToList());
        }

        [HttpPost]
        public IActionResult Add(FuelSale sale)
        {
            sale.Revenue = sale.PricePerLiter * (decimal)sale.Quantity;
            sale.SaleTime = DateTime.Now;

            _context.FuelSales.Add(sale);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var sale = _context.FuelSales.Find(id);
            if (sale != null)
            {
                _context.FuelSales.Remove(sale);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
