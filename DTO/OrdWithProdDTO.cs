using System.ComponentModel.DataAnnotations;

namespace Market.DTO
{
    public class OrdWithProdDTO
    {
        [Key]
        public int ProdID { get; set; }
        public string ProdName { get; set; }

        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public float TotalPrice => (float)(Price * Quantity);

    }

}
