using FUNewsManagement.DAL.Models;

namespace FUNewsManagement.Repositories.Interfaces
{
    public interface INewsArticleRepository
    {
        IEnumerable<NewsArticle> GetAll();
        IEnumerable<NewsArticle> GetActive();
        NewsArticle? GetById(string id);
        void Add(NewsArticle article, List<int>? tagIds = null);
        void Update(NewsArticle article, List<int>? tagIds = null);
        void Delete(string id);
        IEnumerable<NewsArticle> Search(string? keyword, bool? status = null);
        IEnumerable<NewsArticle> GetByCreator(short creatorId);
        IEnumerable<NewsArticle> GetByDateRange(DateTime startDate, DateTime endDate);
        string GenerateNewId();
    }
}
