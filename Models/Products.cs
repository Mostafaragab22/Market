using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
namespace Market.Models
{
    public class Products
    {
        [Key]
        public int Id{ get; set; }
        public string Title { get; set; }

        public float Price { get; set; }
        public int Count { get; set; }
        public string Category { get; set; }
        public string ImageUrl { get; set; }

        public string Description { get; set; }
        
    }

}

