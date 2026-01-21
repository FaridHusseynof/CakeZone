using System.ComponentModel.DataAnnotations;

namespace CakeZone.Areas.AdminPanel.ViewModels
{
    public class UpdateVM
    {
        public int id_ { get; set; }
        public IFormFile? imageFile { get; set; }
        [Required, Range(0, 100)]
        public decimal price { get; set; }
        [Required, Length(3, 30)]
        public string title { get; set; }
        [Required, MaxLength(120)]
        public string description { get; set; }
        public string? imageURL { get; set; }

    }
}
