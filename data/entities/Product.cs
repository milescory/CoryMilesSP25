using System.ComponentModel.DataAnnotations;

namespace CoryMilesSP25.data.entities
{
    public class Product
    {
        [Key]
        public int ProductID { get; set; }

        [Required]
        public string ProductName { get; set; }

        [Required]
        public string ProductDesc { get; set; }

        [Required]
        public decimal ClothingPrice { get; set; }


        //? after data type if accepts nulls

        [Required]
        public string? ImagePath { get; set; }

        [Required]
        public int SizeID { get; set; }

        [Required]
        public int TypeID { get; set; }

        [Required]
        public int ColorID { get; set; }




    }
}
