using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Market.Models
{
    public class Account : IdentityUser
    {
        public string Frist { get; set; }
        public string Last { get; set; }

        [Required, Phone]
        public string Phone { get; set; }
        public float Age { get; set; }




    } 
}
