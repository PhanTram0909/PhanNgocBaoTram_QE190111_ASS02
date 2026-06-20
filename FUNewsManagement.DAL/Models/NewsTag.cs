using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FUNewsManagement.DAL.Models
{
    public class NewsTag
    {
        [StringLength(50)]
        public string? NewsArticleID { get; set; }

        public int TagID { get; set; }

        // Navigation
        [ForeignKey("NewsArticleID")]
        public virtual NewsArticle? NewsArticle { get; set; }

        [ForeignKey("TagID")]
        public virtual Tag? Tag { get; set; }
    }
}
