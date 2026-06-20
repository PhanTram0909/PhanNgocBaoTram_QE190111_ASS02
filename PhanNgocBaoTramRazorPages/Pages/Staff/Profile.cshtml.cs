using FUNewsManagement.DAL.Models;
using FUNewsManagement.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PhanNgocBaoTramRazorPages.Pages.Staff
{
    public class ProfileModel : PageModel
    {
        private readonly ISystemAccountRepository _accountRepo;

        public SystemAccount? Account { get; set; }

        public ProfileModel(ISystemAccountRepository accountRepo)
        {
            _accountRepo = accountRepo;
        }

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetString("AccountRole") != "Staff")
                return RedirectToPage("/Login");

            if (short.TryParse(HttpContext.Session.GetString("AccountID"), out short id))
                Account = _accountRepo.GetById(id);

            return Page();
        }

        public IActionResult OnPost(short AccountID, string AccountName, string AccountEmail,
            string? NewPassword, string? ConfirmPassword)
        {
            if (HttpContext.Session.GetString("AccountRole") != "Staff")
                return RedirectToPage("/Login");

            if (!string.IsNullOrEmpty(NewPassword) && NewPassword != ConfirmPassword)
            {
                TempData["ErrorMessage"] = "Passwords do not match.";
                Account = _accountRepo.GetById(AccountID);
                return Page();
            }

            try
            {
                var account = new SystemAccount
                {
                    AccountID = AccountID,
                    AccountName = AccountName,
                    AccountEmail = AccountEmail,
                    AccountPassword = NewPassword ?? ""
                };
                _accountRepo.Update(account);

                // Update session name
                HttpContext.Session.SetString("AccountName", AccountName);
                HttpContext.Session.SetString("AccountEmail", AccountEmail);

                TempData["SuccessMessage"] = "Profile updated successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error updating profile: " + ex.Message;
            }
            return RedirectToPage();
        }
    }
}
