namespace Market.DTO
{
    public class OrderDTO
    {
        
        public int Num { get; set; }
        public OrdWithUserDTO User { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; }
        public List<OrdWithProdDTO> Products { get; set; }
        
    }
}

