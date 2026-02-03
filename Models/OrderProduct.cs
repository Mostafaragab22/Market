using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Market.Models
{
    public class OrderProduct
    {
        
            [Key]
            public int Id { get; set; }

            [ForeignKey("Order")]
            public int OrderNum { get; set; }
            public Orders Order { get; set; }

            [ForeignKey("Product")]
            public int ProductId { get; set; }
            public Products Product { get; set; }

            public int Quantity { get; set; }

            public float Price { get; set; } 
        }

    }
