using System;
using System.ComponentModel.DataAnnotations;

namespace BLL.DTOs
{
    public class NewsArticleDTO
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        [Required]
        public DateTime PublishDate { get; set; }

        [Required]
        public string CategoryName { get; set; }

        [Required]
        public string NewsSourceName { get; set; }
    }
}