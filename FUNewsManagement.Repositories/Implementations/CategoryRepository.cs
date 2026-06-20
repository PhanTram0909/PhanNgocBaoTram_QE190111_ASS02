using FUNewsManagement.DAL;
using FUNewsManagement.DAL.Models;
using FUNewsManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FUNewsManagement.Repositories.Implementations
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly IDbContextFactory<FUNewsManagementContext> _contextFactory;

        public CategoryRepository(IDbContextFactory<FUNewsManagementContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public IEnumerable<Category> GetAll()
        {
            using var context = _contextFactory.CreateDbContext();
            return context.Categories
                .Include(c => c.ParentCategory)
                .OrderBy(c => c.CategoryName)
                .ToList();
        }

        public IEnumerable<Category> GetActive()
        {
            using var context = _contextFactory.CreateDbContext();
            return context.Categories
                .Where(c => c.IsActive == true)
                .Include(c => c.ParentCategory)
                .OrderBy(c => c.CategoryName)
                .ToList();
        }

        public Category? GetById(short id)
        {
            using var context = _contextFactory.CreateDbContext();
            return context.Categories
                .Include(c => c.ParentCategory)
                .FirstOrDefault(c => c.CategoryID == id);
        }

        public void Add(Category category)
        {
            using var context = _contextFactory.CreateDbContext();
            context.Categories.Add(category);
            context.SaveChanges();
        }

        public void Update(Category category)
        {
            using var context = _contextFactory.CreateDbContext();
            var existing = context.Categories.Find(category.CategoryID);
            if (existing != null)
            {
                existing.CategoryName = category.CategoryName;
                existing.CategoryDescription = category.CategoryDescription;
                existing.ParentCategoryID = category.ParentCategoryID;
                existing.IsActive = category.IsActive;
                context.SaveChanges();
            }
        }

        public bool Delete(short id)
        {
            using var context = _contextFactory.CreateDbContext();
            // Check if category is used in any news article
            bool isInUse = context.NewsArticles.Any(n => n.CategoryID == id);
            if (isInUse) return false;

            var category = context.Categories.Find(id);
            if (category != null)
            {
                context.Categories.Remove(category);
                context.SaveChanges();
            }
            return true;
        }

        public IEnumerable<Category> Search(string? keyword)
        {
            using var context = _contextFactory.CreateDbContext();
            if (string.IsNullOrWhiteSpace(keyword))
                return context.Categories.Include(c => c.ParentCategory).OrderBy(c => c.CategoryName).ToList();

            keyword = keyword.ToLower();
            return context.Categories
                .Include(c => c.ParentCategory)
                .Where(c => c.CategoryName != null && c.CategoryName.ToLower().Contains(keyword))
                .OrderBy(c => c.CategoryName)
                .ToList();
        }
    }
}
