using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
namespace Market.Models
{
    public class Users
    {
        [Key]

        public int UserID { get; set; }
        public string Username { get; set; }
      
        [Required, EmailAddress]
        public String Email { get; set; }
        public float Age { get; set; }

        [Required, Phone]
        public string Phone { get; set; }
        public int orderCount { get; set; }
        public string roles { get; set; } = "user";
        
    }
}
