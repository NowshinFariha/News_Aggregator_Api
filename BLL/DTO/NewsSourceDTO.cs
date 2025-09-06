using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Remoting.Activation;

namespace BLL.DTOs
{
    public class NewsSourceDTO
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        public string Website { get; set; }
    }
}