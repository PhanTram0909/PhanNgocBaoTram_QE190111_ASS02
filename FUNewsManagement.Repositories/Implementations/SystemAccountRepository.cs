using FUNewsManagement.DAL;
using FUNewsManagement.DAL.Models;
using FUNewsManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FUNewsManagement.Repositories.Implementations
{
    public class SystemAccountRepository : ISystemAccountRepository
    {
        private readonly IDbContextFactory<FUNewsManagementContext> _contextFactory;

        public SystemAccountRepository(IDbContextFactory<FUNewsManagementContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public IEnumerable<SystemAccount> GetAll()
        {
            using var context = _contextFactory.CreateDbContext();
            return context.SystemAccounts.OrderBy(a => a.AccountID).ToList();
        }

        public SystemAccount? GetById(short id)
        {
            using var context = _contextFactory.CreateDbContext();
            return context.SystemAccounts.FirstOrDefault(a => a.AccountID == id);
        }

        public SystemAccount? GetByEmail(string email)
        {
            using var context = _contextFactory.CreateDbContext();
            return context.SystemAccounts
                .FirstOrDefault(a => a.AccountEmail != null &&
                                     a.AccountEmail.ToLower() == email.ToLower());
        }

        public SystemAccount? Login(string email, string password)
        {
            using var context = _contextFactory.CreateDbContext();
            return context.SystemAccounts
                .FirstOrDefault(a => a.AccountEmail != null &&
                                     a.AccountEmail.ToLower() == email.ToLower() &&
                                     a.AccountPassword == password);
        }

        public void Add(SystemAccount account)
        {
            using var context = _contextFactory.CreateDbContext();
            context.SystemAccounts.Add(account);
            context.SaveChanges();
        }

        public void Update(SystemAccount account)
        {
            using var context = _contextFactory.CreateDbContext();
            var existing = context.SystemAccounts.Find(account.AccountID);
            if (existing != null)
            {
                existing.AccountName = account.AccountName;
                existing.AccountEmail = account.AccountEmail;
                existing.AccountRole = account.AccountRole;
                if (!string.IsNullOrEmpty(account.AccountPassword))
                    existing.AccountPassword = account.AccountPassword;
                context.SaveChanges();
            }
        }

        public void Delete(short id)
        {
            using var context = _contextFactory.CreateDbContext();
            var account = context.SystemAccounts.Find(id);
            if (account != null)
            {
                context.SystemAccounts.Remove(account);
                context.SaveChanges();
            }
        }

        public IEnumerable<SystemAccount> Search(string? keyword)
        {
            using var context = _contextFactory.CreateDbContext();
            if (string.IsNullOrWhiteSpace(keyword))
                return context.SystemAccounts.OrderBy(a => a.AccountID).ToList();

            keyword = keyword.ToLower();
            return context.SystemAccounts
                .Where(a => (a.AccountName != null && a.AccountName.ToLower().Contains(keyword)) ||
                            (a.AccountEmail != null && a.AccountEmail.ToLower().Contains(keyword)))
                .OrderBy(a => a.AccountID)
                .ToList();
        }

        public short GetNextId()
        {
            using var context = _contextFactory.CreateDbContext();
            var maxId = context.SystemAccounts.Any()
                ? context.SystemAccounts.Max(a => a.AccountID)
                : (short)0;
            return (short)(maxId + 1);
        }
    }
}
