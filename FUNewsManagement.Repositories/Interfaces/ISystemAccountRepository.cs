using FUNewsManagement.DAL.Models;

namespace FUNewsManagement.Repositories.Interfaces
{
    public interface ISystemAccountRepository
    {
        IEnumerable<SystemAccount> GetAll();
        SystemAccount? GetById(short id);
        SystemAccount? GetByEmail(string email);
        SystemAccount? Login(string email, string password);
        void Add(SystemAccount account);
        void Update(SystemAccount account);
        void Delete(short id);
        IEnumerable<SystemAccount> Search(string? keyword);
        short GetNextId();
    }
}
