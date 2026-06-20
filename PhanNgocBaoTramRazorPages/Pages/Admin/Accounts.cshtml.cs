using FUNewsManagement.DAL.Models;
using FUNewsManagement.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PhanNgocBaoTramRazorPages.Pages.Admin
{
    public class AccountsModel : PageModel
    {
        private readonly ISystemAccountRepository _accountRepo;

        public List<SystemAccount> Accounts { get; set; } = new();
        public string? Keyword { get; set; }

        public AccountsModel(ISystemAccountRepository accountRepo)
        {
            _accountRepo = accountRepo;
        }

        private IActionResult CheckAdmin()
        {
            if (HttpContext.Session.GetString("AccountRole") != "Admin")
                return RedirectToPage("/Login");
            return null!;
        }

        public IActionResult OnGet(string? keyword)
        {
            var check = CheckAdmin();
            if (check != null) return check;

            Keyword = keyword;
            Accounts = _accountRepo.Search(keyword).ToList();
            return Page();
        }

        public IActionResult OnPostCreate(short AccountID, string AccountName, string AccountEmail,
            int AccountRole, string AccountPassword)
        {
            var check = CheckAdmin();
            if (check != null) return check;

            try
            {
                var account = new SystemAccount
                {
                    AccountID = AccountID,
                    AccountName = AccountName,
                    AccountEmail = AccountEmail,
                    AccountRole = AccountRole,
                    AccountPassword = AccountPassword
                };
                _accountRepo.Add(account);
                TempData["SuccessMessage"] = $"Account '{AccountName}' created successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error creating account: " + ex.Message;
            }
            return RedirectToPage();
        }

        public IActionResult OnPostUpdate(short AccountID, string AccountName, string AccountEmail,
            int AccountRole, string? AccountPassword)
        {
            var check = CheckAdmin();
            if (check != null) return check;

            try
            {
                var account = new SystemAccount
                {
                    AccountID = AccountID,
                    AccountName = AccountName,
                    AccountEmail = AccountEmail,
                    AccountRole = AccountRole,
                    AccountPassword = AccountPassword ?? ""
                };
                _accountRepo.Update(account);
                TempData["SuccessMessage"] = $"Account '{AccountName}' updated successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error updating account: " + ex.Message;
            }
            return RedirectToPage();
        }

        public IActionResult OnPostDelete(short AccountID)
        {
            var check = CheckAdmin();
            if (check != null) return check;

            try
            {
                _accountRepo.Delete(AccountID);
                TempData["SuccessMessage"] = "Account deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error deleting account: " + ex.Message;
            }
            return RedirectToPage();
        }
    }
}
