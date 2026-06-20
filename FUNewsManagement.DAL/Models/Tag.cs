using System.ComponentModel.DataAnnotations;

namespace FUNewsManagement.DAL.Models
{
    public class Tag
    {
        [Key]
        public int TagID { get; set; }

        [Required(ErrorMessage = "Tag name is required")]
        [StringLength(200, ErrorMessage = "Tag name cannot exceed 200 characters")]
        [Display(Name = "Tag Name")]
        public string? TagName { get; set; }

        [StringLength(500)]
        [Display(Name = "Note")]
        public string? Note { get; set; }

        // Navigation
        public virtual ICollection<NewsTag> NewsTags { get; set; } = new List<NewsTag>();
    }
}
