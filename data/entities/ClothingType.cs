using System.ComponentModel.DataAnnotations;

namespace CoryMilesSP25.data.entities
{
    public class ClothingType
    {
        [Key]
        public int TypeID { get; set; }

        public string ClothingTypeName { get; set; }

    }
}
