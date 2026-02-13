using System.ComponentModel.DataAnnotations;

namespace CoryMilesSP25.data.entities
{
    public class viewProduct
    {
        [Key]
        public int ProductID { get; set; }
        public int ColorID { get; set; }
        public int TypeID { get; set; }
        public int SizeID { get; set; }
        public string ProductName { get; set; }
        public string ClothingTypeName { get; set; }
        public string SizeName { get; set; }
        public string ColorName { get; set; }
        public string ImagePath { get; set; }
        public decimal ClothingPrice { get; set; }
        public string ProductDesc { get; set; }
        
    }
}
