using FUNewsManagement.DAL.Models;
using FUNewsManagement.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PhanNgocBaoTramRazorPages.Pages
{
    public class IndexModel : PageModel
    {
        private readonly INewsArticleRepository _newsRepo;

        public List<NewsArticle> Articles { get; set; } = new();
        public string? Keyword { get; set; }

        public IndexModel(INewsArticleRepository newsRepo)
        {
            _newsRepo = newsRepo;
        }

        public void OnGet(string? keyword)
        {
            Keyword = keyword;
            var articles = _newsRepo.GetActive();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.ToLower();
                articles = articles.Where(a =>
                    (a.NewsTitle != null && a.NewsTitle.ToLower().Contains(kw)) ||
                    (a.Headline != null && a.Headline.ToLower().Contains(kw)));
            }

            Articles = articles.ToList();
        }
    }
}
