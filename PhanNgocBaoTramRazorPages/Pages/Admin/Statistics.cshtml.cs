using FUNewsManagement.DAL.Models;
using FUNewsManagement.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PhanNgocBaoTramRazorPages.Pages.Admin
{
    public class StatisticsModel : PageModel
    {
        private readonly INewsArticleRepository _newsRepo;

        public List<NewsArticle> Articles { get; set; } = new();
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public StatisticsModel(INewsArticleRepository newsRepo)
        {
            _newsRepo = newsRepo;
        }

        public IActionResult OnGet(DateTime? startDate, DateTime? endDate)
        {
            if (HttpContext.Session.GetString("AccountRole") != "Admin")
                return RedirectToPage("/Login");

            StartDate = startDate;
            EndDate = endDate ?? (startDate.HasValue ? DateTime.Now : null);

            if (StartDate.HasValue && EndDate.HasValue)
            {
                Articles = _newsRepo.GetByDateRange(StartDate.Value, EndDate.Value)
                    .OrderByDescending(a => a.CreatedDate)
                    .ToList();
            }
            return Page();
        }
    }
}
