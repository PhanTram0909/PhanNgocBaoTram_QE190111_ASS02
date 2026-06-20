using FUNewsManagement.DAL;
using FUNewsManagement.DAL.Models;
using FUNewsManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FUNewsManagement.Repositories.Implementations
{
    public class NewsArticleRepository : INewsArticleRepository
    {
        private readonly IDbContextFactory<FUNewsManagementContext> _contextFactory;

        public NewsArticleRepository(IDbContextFactory<FUNewsManagementContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public IEnumerable<NewsArticle> GetAll()
        {
            using var context = _contextFactory.CreateDbContext();
            return context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.NewsTags).ThenInclude(nt => nt.Tag)
                .OrderByDescending(n => n.CreatedDate)
                .ToList();
        }

        public IEnumerable<NewsArticle> GetActive()
        {
            using var context = _contextFactory.CreateDbContext();
            return context.NewsArticles
                .Where(n => n.NewsStatus == true)
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.NewsTags).ThenInclude(nt => nt.Tag)
                .OrderByDescending(n => n.CreatedDate)
                .ToList();
        }

        public NewsArticle? GetById(string id)
        {
            using var context = _contextFactory.CreateDbContext();
            return context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.UpdatedBy)
                .Include(n => n.NewsTags).ThenInclude(nt => nt.Tag)
                .FirstOrDefault(n => n.NewsArticleID == id);
        }

        public void Add(NewsArticle article, List<int>? tagIds = null)
        {
            using var context = _contextFactory.CreateDbContext();
            context.NewsArticles.Add(article);

            if (tagIds != null && tagIds.Any())
            {
                foreach (var tagId in tagIds)
                {
                    context.NewsTags.Add(new NewsTag
                    {
                        NewsArticleID = article.NewsArticleID,
                        TagID = tagId
                    });
                }
            }
            context.SaveChanges();
        }

        public void Update(NewsArticle article, List<int>? tagIds = null)
        {
            using var context = _contextFactory.CreateDbContext();
            var existing = context.NewsArticles
                .Include(n => n.NewsTags)
                .FirstOrDefault(n => n.NewsArticleID == article.NewsArticleID);

            if (existing != null)
            {
                existing.NewsTitle = article.NewsTitle;
                existing.Headline = article.Headline;
                existing.NewsContent = article.NewsContent;
                existing.NewsSource = article.NewsSource;
                existing.CategoryID = article.CategoryID;
                existing.NewsStatus = article.NewsStatus;
                existing.UpdatedByID = article.UpdatedByID;
                existing.ModifiedDate = DateTime.Now;

                // Update tags: remove all existing, add new ones
                context.NewsTags.RemoveRange(existing.NewsTags);
                if (tagIds != null && tagIds.Any())
                {
                    foreach (var tagId in tagIds)
                    {
                        context.NewsTags.Add(new NewsTag
                        {
                            NewsArticleID = existing.NewsArticleID,
                            TagID = tagId
                        });
                    }
                }
                context.SaveChanges();
            }
        }

        public void Delete(string id)
        {
            using var context = _contextFactory.CreateDbContext();
            var article = context.NewsArticles.Find(id);
            if (article != null)
            {
                context.NewsArticles.Remove(article);
                context.SaveChanges();
            }
        }

        public IEnumerable<NewsArticle> Search(string? keyword, bool? status = null)
        {
            using var context = _contextFactory.CreateDbContext();
            var query = context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .AsQueryable();

            if (status.HasValue)
                query = query.Where(n => n.NewsStatus == status.Value);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.ToLower();
                query = query.Where(n =>
                    (n.NewsTitle != null && n.NewsTitle.ToLower().Contains(kw)) ||
                    (n.Headline != null && n.Headline.ToLower().Contains(kw)));
            }

            return query.OrderByDescending(n => n.CreatedDate).ToList();
        }

        public IEnumerable<NewsArticle> GetByCreator(short creatorId)
        {
            using var context = _contextFactory.CreateDbContext();
            return context.NewsArticles
                .Where(n => n.CreatedByID == creatorId)
                .Include(n => n.Category)
                .Include(n => n.NewsTags).ThenInclude(nt => nt.Tag)
                .OrderByDescending(n => n.CreatedDate)
                .ToList();
        }

        public IEnumerable<NewsArticle> GetByDateRange(DateTime startDate, DateTime endDate)
        {
            using var context = _contextFactory.CreateDbContext();
            var endOfDay = endDate.Date.AddDays(1).AddTicks(-1);
            return context.NewsArticles
                .Where(n => n.CreatedDate >= startDate.Date && n.CreatedDate <= endOfDay)
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .OrderByDescending(n => n.CreatedDate)
                .ToList();
        }

        public string GenerateNewId()
        {
            using var context = _contextFactory.CreateDbContext();
            var date = DateTime.Now.ToString("yyyyMMdd");
            var prefix = $"NA-{date}-";
            var existing = context.NewsArticles
                .Where(n => n.NewsArticleID != null && n.NewsArticleID.StartsWith(prefix))
                .Select(n => n.NewsArticleID)
                .ToList();

            int seq = 1;
            while (existing.Contains($"{prefix}{seq:D3}"))
                seq++;

            return $"{prefix}{seq:D3}";
        }
    }
}
