using System.ComponentModel.DataAnnotations;

namespace CoryMilesSP25.data.entities
{
    public class ClothingSize
    {
        [Key]
        public int SizeID { get; set; }

        public string SizeName { get; set; }

    }
}
