using System.ComponentModel.DataAnnotations;

namespace PCBuffet.Models
{
    public class Parts
    {
        public int PartsID { get; set; }

        [Required (ErrorMessage = "Please enter group.")]
        public string PartGroup { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a name.")]
        public string PartName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter the Brand.")]
        public string PartBrand { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter the amount of that part.")]
        [Range(0, 999, ErrorMessage = "Amount must be between 0 to 999.")]
        public int? PartAmount { get; set; }

        [Required(ErrorMessage = "Please enter the image path.")]
        public string ImgName { get; set; } = string.Empty;

        public bool IsInCart { get; set; }

        public bool IsInWishList { get; set; }

        public double PartCost { get; set; }
    }
}
