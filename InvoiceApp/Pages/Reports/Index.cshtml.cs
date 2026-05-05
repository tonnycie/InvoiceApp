using InvoiceApp.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using InvoiceApp.Models;
using System.Text.Json;

namespace InvoiceApp.Pages.Reports
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public string MonthlyRevenueJson { get; set; } = "";
        public decimal TotalRevenue { get; set; }
        public int TotalInvoices { get; set; }
        public int PaidInvoices { get; set; }

        public void OnGet()
        {
            var currentYear = DateTime.Now.Year;

            var invoices = _context.Invoices
                .Where(i => i.IssueDate.HasValue && i.IssueDate.Value.Year == currentYear)
                .ToList();

            TotalInvoices = invoices.Count;
            PaidInvoices = invoices.Count(i => i.Status == "Paid");
            TotalRevenue = invoices.Sum(i => i.UnitPrice * i.Quantity);

            var monthly = Enumerable.Range(1, 12).Select(month => new
            {
                month,
                revenue = invoices
                    .Where(i => i.IssueDate!.Value.Month == month)
                    .Sum(i => i.UnitPrice * i.Quantity)
            }).ToList();

            MonthlyRevenueJson = JsonSerializer.Serialize(monthly);
        }
    }
}