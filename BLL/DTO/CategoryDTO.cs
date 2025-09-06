using System;
using System.ComponentModel.DataAnnotations;

namespace BLL.DTOs
{
    public class CategoryDTO
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }
    }
}