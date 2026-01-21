using System.ComponentModel.DataAnnotations;

namespace CakeZone.Models
{
    public class Cake: BaseModel
    {
        [Required, Range(0,100)]
        public decimal Price { get; set; }
        [Required, Length(3,30)]
        public string Title { get; set; }
        [Required, MaxLength(120)]
        public string Description { get; set; }
        public string ImageURL { get; set; }
    }
}
