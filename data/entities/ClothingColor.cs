using System.ComponentModel.DataAnnotations;

namespace CoryMilesSP25.data.entities
{
    public class ClothingColor
    {
        [Key]
        public int ColorID { get; set; }

        public string ColorName { get; set; }

    }
}
