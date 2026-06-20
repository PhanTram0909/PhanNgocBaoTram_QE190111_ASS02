using FUNewsManagement.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PhanNgocBaoTramRazorPages.Pages
{
    public class LoginModel : PageModel
    {
        private readonly ISystemAccountRepository _accountRepo;
        private readonly IConfiguration _configuration;

        public string? ErrorMessage { get; set; }
        public string? Email { get; set; }

        public LoginModel(ISystemAccountRepository accountRepo, IConfiguration configuration)
        {
            _accountRepo = accountRepo;
            _configuration = configuration;
        }

        public IActionResult OnGet()
        {
            // If already logged in, redirect
            if (HttpContext.Session.GetString("AccountRole") != null)
                return RedirectBasedOnRole(HttpContext.Session.GetString("AccountRole")!);
            return Page();
        }

        public IActionResult OnPost(string Email, string Password)
        {
            this.Email = Email;

            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Please enter email and password.";
                return Page();
            }

            // Check Admin account from appsettings
            var adminEmail = _configuration["AdminAccount:Email"];
            var adminPassword = _configuration["AdminAccount:Password"];

            if (Email.Equals(adminEmail, StringComparison.OrdinalIgnoreCase) && Password == adminPassword)
            {
                HttpContext.Session.SetString("AccountID", "0");
                HttpContext.Session.SetString("AccountName", "Administrator");
                HttpContext.Session.SetString("AccountEmail", Email);
                HttpContext.Session.SetString("AccountRole", "Admin");
                return RedirectToPage("/Admin/Accounts");
            }

            // Check DB accounts
            var account = _accountRepo.Login(Email, Password);
            if (account == null)
            {
                ErrorMessage = "Invalid email or password.";
                return Page();
            }

            // Determine role
            string role = account.AccountRole switch
            {
                1 => "Staff",
                2 => "Lecturer",
                _ => "Unknown"
            };

            if (role == "Unknown")
            {
                ErrorMessage = "Your account role is not configured.";
                return Page();
            }

            HttpContext.Session.SetString("AccountID", account.AccountID.ToString());
            HttpContext.Session.SetString("AccountName", account.AccountName ?? "");
            HttpContext.Session.SetString("AccountEmail", account.AccountEmail ?? "");
            HttpContext.Session.SetString("AccountRole", role);

            return RedirectBasedOnRole(role);
        }

        private IActionResult RedirectBasedOnRole(string role) => role switch
        {
            "Admin" => RedirectToPage("/Admin/Accounts"),
            "Staff" => RedirectToPage("/Staff/NewsArticles"),
            "Lecturer" => RedirectToPage("/Lecturer/News"),
            _ => RedirectToPage("/Index")
        };
    }
}
