using FUNewsManagement.DAL.Models;
using FUNewsManagement.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PhanNgocBaoTramRazorPages.Pages.Staff
{
    public class NewsHistoryModel : PageModel
    {
        private readonly INewsArticleRepository _newsRepo;

        public List<NewsArticle> Articles { get; set; } = new();

        public NewsHistoryModel(INewsArticleRepository newsRepo)
        {
            _newsRepo = newsRepo;
        }

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetString("AccountRole") != "Staff")
                return RedirectToPage("/Login");

            if (short.TryParse(HttpContext.Session.GetString("AccountID"), out short accountId))
            {
                Articles = _newsRepo.GetByCreator(accountId).ToList();
            }
            return Page();
        }
    }
}
