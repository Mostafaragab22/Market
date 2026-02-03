using System.ComponentModel.DataAnnotations;

namespace Market.DTO
{
    public class OrdWithUserDTO
    {
        [Key]
        public int UserID { get; set; }
        public string UserName { get; set; }
    }
}
