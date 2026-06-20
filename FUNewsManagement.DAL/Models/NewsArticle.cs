using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FUNewsManagement.DAL.Models
{
    public class NewsArticle
    {
        [Key]
        [StringLength(50)]
        public string? NewsArticleID { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(500, ErrorMessage = "Title cannot exceed 500 characters")]
        [Display(Name = "Title")]
        public string? NewsTitle { get; set; }

        [Required(ErrorMessage = "Headline is required")]
        [StringLength(500, ErrorMessage = "Headline cannot exceed 500 characters")]
        [Display(Name = "Headline")]
        public string? Headline { get; set; }

        [Display(Name = "Created Date")]
        public DateTime? CreatedDate { get; set; }

        [Required(ErrorMessage = "Content is required")]
        [Display(Name = "Content")]
        public string? NewsContent { get; set; }

        [StringLength(500)]
        [Display(Name = "Source")]
        public string? NewsSource { get; set; }

        [Required(ErrorMessage = "Category is required")]
        [Display(Name = "Category")]
        public short? CategoryID { get; set; }

        [Display(Name = "Status")]
        public bool? NewsStatus { get; set; }

        [Display(Name = "Created By")]
        public short? CreatedByID { get; set; }

        [Display(Name = "Updated By")]
        public short? UpdatedByID { get; set; }

        [Display(Name = "Modified Date")]
        public DateTime? ModifiedDate { get; set; }

        // Navigation
        [ForeignKey("CategoryID")]
        public virtual Category? Category { get; set; }

        [ForeignKey("CreatedByID")]
        public virtual SystemAccount? CreatedBy { get; set; }

        [ForeignKey("UpdatedByID")]
        public virtual SystemAccount? UpdatedBy { get; set; }

        public virtual ICollection<NewsTag> NewsTags { get; set; } = new List<NewsTag>();
    }
}
