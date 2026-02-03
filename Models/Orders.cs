using Market.DTO;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
namespace Market.Models
{
    public class Orders
    {
        [Key]
        public int Num { get; set; }

        [ForeignKey("UserID")]
        public int UserID { get; set; }
        public string UserName { get; set; }
        public DateTime Date { get; set; }
        public int Quantity { get; set; }
        public List<OrdWithProdDTO> Product { get; set; } = new();
       
        public string Status { get; set; } = "Pending";
        public float  TotalPrice => (float)Product.Sum(p => p.Price * p.Quantity);
    }

}
