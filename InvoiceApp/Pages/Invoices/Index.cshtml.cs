using InvoiceApp.Models;
using InvoiceApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace InvoiceApp.Pages.Invoices
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Invoice> Invoices { get; set; } = new();

        // Search (optional)
        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        // Pagination
        [BindProperty(SupportsGet = true)]
        public int PageIndex { get; set; } = 1;

        [BindProperty(SupportsGet = true)]
        public int PageSize { get; set; } = 10;

        public int TotalCount { get; set; }
        public int TotalPages { get; set; }

        public async Task OnGetAsync()
        {
            // Safety limits (prevents crazy values)
            if (PageIndex < 1) PageIndex = 1;
            if (PageSize < 5) PageSize = 5;
            if (PageSize > 100) PageSize = 100;

            IQueryable<Invoice> query = _context.Invoices.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                var term = SearchTerm.Trim();

                query = query.Where(i =>
                    i.Status.Contains(term) ||
                    i.Service.Contains(term) ||
                    i.ClientName.Contains(term) ||
                    i.Email.Contains(term) ||
                    i.Phone.Contains(term) ||
                    i.Address.Contains(term) ||
                    i.Number.Contains(term) // if Number is int, change to i.Number.ToString().Contains(term)
                );
            }

            TotalCount = await query.CountAsync();
            TotalPages = (int)Math.Ceiling(TotalCount / (double)PageSize);

            if (TotalPages == 0) TotalPages = 1;
            if (PageIndex > TotalPages) PageIndex = TotalPages;

            Invoices = await query
                .OrderByDescending(i => i.Id)
                .Skip((PageIndex - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }
    }
}
