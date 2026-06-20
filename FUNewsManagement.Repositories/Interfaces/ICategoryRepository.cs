using FUNewsManagement.DAL.Models;

namespace FUNewsManagement.Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        IEnumerable<Category> GetAll();
        IEnumerable<Category> GetActive();
        Category? GetById(short id);
        void Add(Category category);
        void Update(Category category);
        bool Delete(short id); // returns false if category is in use
        IEnumerable<Category> Search(string? keyword);
    }
}
