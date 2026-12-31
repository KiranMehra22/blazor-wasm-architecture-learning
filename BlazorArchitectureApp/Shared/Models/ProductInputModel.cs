using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlazorArchitectureApp.Shared.Models
{
    public class ProductInputModel
    {
        [Required(ErrorMessage="Title is required.")]
        public string? Title { get; set; }

        [Required(ErrorMessage = "Price is required.")]
        public int? Price { get; set; }

        public string? Description { get; set; }
    }
}
