using FUNewsManagement.DAL.Models;

namespace FUNewsManagement.Repositories.Interfaces
{
    public interface ITagRepository
    {
        IEnumerable<Tag> GetAll();
        Tag? GetById(int id);
        void Add(Tag tag);
        void Update(Tag tag);
        void Delete(int id);
        IEnumerable<Tag> GetByNewsArticle(string newsArticleId);
    }
}
