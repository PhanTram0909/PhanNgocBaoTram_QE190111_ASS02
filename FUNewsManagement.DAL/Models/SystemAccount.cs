using System.ComponentModel.DataAnnotations;

namespace FUNewsManagement.DAL.Models
{
    public class SystemAccount
    {
        [Key]
        public short AccountID { get; set; }

        [Required(ErrorMessage = "Account name is required")]
        [StringLength(100, ErrorMessage = "Account name cannot exceed 100 characters")]
        [Display(Name = "Account Name")]
        public string? AccountName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(100)]
        [Display(Name = "Email")]
        public string? AccountEmail { get; set; }

        [Display(Name = "Role")]
        public int? AccountRole { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100)]
        [Display(Name = "Password")]
        public string? AccountPassword { get; set; }

        // Navigation
        public virtual ICollection<NewsArticle> CreatedArticles { get; set; } = new List<NewsArticle>();
        public virtual ICollection<NewsArticle> UpdatedArticles { get; set; } = new List<NewsArticle>();
    }
}
