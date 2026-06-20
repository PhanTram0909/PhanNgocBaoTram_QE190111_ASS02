using FUNewsManagement.DAL;
using FUNewsManagement.DAL.Models;
using FUNewsManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FUNewsManagement.Repositories.Implementations
{
    public class TagRepository : ITagRepository
    {
        private readonly IDbContextFactory<FUNewsManagementContext> _contextFactory;

        public TagRepository(IDbContextFactory<FUNewsManagementContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public IEnumerable<Tag> GetAll()
        {
            using var context = _contextFactory.CreateDbContext();
            return context.Tags.OrderBy(t => t.TagName).ToList();
        }

        public Tag? GetById(int id)
        {
            using var context = _contextFactory.CreateDbContext();
            return context.Tags.Find(id);
        }

        public void Add(Tag tag)
        {
            using var context = _contextFactory.CreateDbContext();
            context.Tags.Add(tag);
            context.SaveChanges();
        }

        public void Update(Tag tag)
        {
            using var context = _contextFactory.CreateDbContext();
            var existing = context.Tags.Find(tag.TagID);
            if (existing != null)
            {
                existing.TagName = tag.TagName;
                existing.Note = tag.Note;
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using var context = _contextFactory.CreateDbContext();
            var tag = context.Tags.Find(id);
            if (tag != null)
            {
                context.Tags.Remove(tag);
                context.SaveChanges();
            }
        }

        public IEnumerable<Tag> GetByNewsArticle(string newsArticleId)
        {
            using var context = _contextFactory.CreateDbContext();
            return context.NewsTags
                .Where(nt => nt.NewsArticleID == newsArticleId)
                .Include(nt => nt.Tag)
                .Select(nt => nt.Tag!)
                .ToList();
        }
    }
}
