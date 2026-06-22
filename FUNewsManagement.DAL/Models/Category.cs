using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FUNewsManagement.DAL.Models
{
    public class Category
    {
        [Key]
        public short CategoryID { get; set; }

        [Required(ErrorMessage = "Category name is required")]
        [StringLength(200, ErrorMessage = "Category name cannot exceed 200 characters")]
        [Display(Name = "Category Name")]
        public string? CategoryName { get; set; }

        [Column("CategoryDesciption")]
        [StringLength(500)]
        [Display(Name = "Description")]
        public string? CategoryDescription { get; set; }

        [Display(Name = "Parent Category")]
        public short? ParentCategoryID { get; set; }

        [Display(Name = "Active")]
        public bool? IsActive { get; set; }

        // Navigation
        [ForeignKey("ParentCategoryID")]
        public virtual Category? ParentCategory { get; set; }

        public virtual ICollection<Category> ChildCategories { get; set; } = new List<Category>();
        public virtual ICollection<NewsArticle> NewsArticles { get; set; } = new List<NewsArticle>();
    }
}
