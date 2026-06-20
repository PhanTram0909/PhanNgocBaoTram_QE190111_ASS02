using FUNewsManagement.DAL.Models;
using FUNewsManagement.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using PhanNgocBaoTramRazorPages.Hubs;

namespace PhanNgocBaoTramRazorPages.Pages.Staff
{
    public class NewsArticlesModel : PageModel
    {
        private readonly INewsArticleRepository _newsRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly ITagRepository _tagRepo;
        private readonly IHubContext<NewsHub> _hubContext;

        public List<NewsArticle> Articles { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<Tag> Tags { get; set; } = new();
        public string? Keyword { get; set; }
        public string? StatusFilter { get; set; }

        public NewsArticlesModel(INewsArticleRepository newsRepo, ICategoryRepository categoryRepo,
            ITagRepository tagRepo, IHubContext<NewsHub> hubContext)
        {
            _newsRepo = newsRepo;
            _categoryRepo = categoryRepo;
            _tagRepo = tagRepo;
            _hubContext = hubContext;
        }

        private IActionResult CheckStaff()
        {
            if (HttpContext.Session.GetString("AccountRole") != "Staff")
                return RedirectToPage("/Login");
            return null!;
        }

        private short GetAccountId() =>
            short.TryParse(HttpContext.Session.GetString("AccountID"), out short id) ? id : (short)0;

        private string GetAccountName() =>
            HttpContext.Session.GetString("AccountName") ?? "Staff";

        public IActionResult OnGet(string? keyword, string? status)
        {
            var check = CheckStaff();
            if (check != null) return check;

            Keyword = keyword;
            StatusFilter = status;

            bool? statusBool = status switch
            {
                "true" => true,
                "false" => false,
                _ => null
            };

            Articles = _newsRepo.Search(keyword, statusBool).ToList();
            Categories = _categoryRepo.GetActive().ToList();
            Tags = _tagRepo.GetAll().ToList();
            return Page();
        }

        public async Task<IActionResult> OnPostCreate(string NewsTitle, string Headline, string NewsContent,
            string? NewsSource, short CategoryID, bool NewsStatus, List<int>? TagIds)
        {
            var check = CheckStaff();
            if (check != null) return check;

            try
            {
                var article = new NewsArticle
                {
                    NewsArticleID = _newsRepo.GenerateNewId(),
                    NewsTitle = NewsTitle,
                    Headline = Headline,
                    NewsContent = NewsContent,
                    NewsSource = NewsSource,
                    CategoryID = CategoryID,
                    NewsStatus = NewsStatus,
                    CreatedByID = GetAccountId(),
                    CreatedDate = DateTime.Now
                };
                _newsRepo.Add(article, TagIds);

                // SignalR notification
                await _hubContext.Clients.All.SendAsync("ReceiveNewsUpdate",
                    "Created", NewsTitle, GetAccountName(), DateTime.Now.ToString("HH:mm:ss"));

                TempData["SuccessMessage"] = $"Article '{NewsTitle}' created successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error creating article: " + ex.Message;
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostUpdate(string NewsArticleID, string NewsTitle, string Headline,
            string NewsContent, string? NewsSource, short CategoryID, bool NewsStatus, List<int>? TagIds)
        {
            var check = CheckStaff();
            if (check != null) return check;

            try
            {
                var article = new NewsArticle
                {
                    NewsArticleID = NewsArticleID,
                    NewsTitle = NewsTitle,
                    Headline = Headline,
                    NewsContent = NewsContent,
                    NewsSource = NewsSource,
                    CategoryID = CategoryID,
                    NewsStatus = NewsStatus,
                    UpdatedByID = GetAccountId(),
                    ModifiedDate = DateTime.Now
                };
                _newsRepo.Update(article, TagIds);

                // SignalR notification
                await _hubContext.Clients.All.SendAsync("ReceiveNewsUpdate",
                    "Updated", NewsTitle, GetAccountName(), DateTime.Now.ToString("HH:mm:ss"));

                TempData["SuccessMessage"] = $"Article '{NewsTitle}' updated successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error updating article: " + ex.Message;
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDelete(string NewsArticleID)
        {
            var check = CheckStaff();
            if (check != null) return check;

            try
            {
                var article = _newsRepo.GetById(NewsArticleID);
                string title = article?.NewsTitle ?? NewsArticleID;

                _newsRepo.Delete(NewsArticleID);

                // SignalR notification
                await _hubContext.Clients.All.SendAsync("ReceiveNewsUpdate",
                    "Deleted", title, GetAccountName(), DateTime.Now.ToString("HH:mm:ss"));

                TempData["SuccessMessage"] = "Article deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error deleting article: " + ex.Message;
            }
            return RedirectToPage();
        }
    }
}
