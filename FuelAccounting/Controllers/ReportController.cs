using FuelAccounting.Data;
using FuelAccounting.Models;
using Microsoft.AspNetCore.Mvc;

namespace FuelAccounting.Controllers
{
    public class ReportController : Controller
    {
        private readonly AppDbContext _context;

        public ReportController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(DateTime? from, DateTime? to)
        {
            var report = new List<FinancialReportRow>();

            if (from.HasValue && to.HasValue)
            {
                report.AddRange(
                    _context.FuelReceipts
                        .Where(r => r.ReceiptDate >= from && r.ReceiptDate <= to)
                        .Select(r => new FinancialReportRow
                        {
                            Type = "Прием",
                            FuelType = r.FuelType,
                            Quantity = r.Quantity,
                            Amount = r.TotalAmount,
                            Date = r.ReceiptDate
                        })
                );

                report.AddRange(
                    _context.FuelSales
                        .Where(s => s.SaleTime >= from && s.SaleTime <= to)
                        .Select(s => new FinancialReportRow
                        {
                            Type = "Продажа",
                            FuelType = s.FuelType,
                            Quantity = s.Quantity,
                            Amount = s.Revenue,
                            Date = s.SaleTime
                        })
                );
            }

            return View(report);
        }
    }
}
