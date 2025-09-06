using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BikeStore.Models
{
    public class Bike
    {
        public int BikeId { get; set; }

        [Required(ErrorMessage ="Please enter a manufacturer.")]
        [StringLength(50, MinimumLength =5, ErrorMessage = "Please enter a manufacturer with 5 to 50 characters.")]
        public string? Manufacturer { get; set; }

        [Required(ErrorMessage = "Please enter a model.")]
        [StringLength(50, MinimumLength = 5, ErrorMessage = "Please enter a model with 5 to 50 characters.")]
        public string? Model { get; set; }

        [Required(ErrorMessage ="Please enter a year.")]
        [Range(1990, 2025, ErrorMessage ="Please enter a year between 1990 and 2025")]
        public  int? Year { get; set; }

        [DataType(DataType.Currency)]
        [Column(TypeName ="decimal(18, 2)")]
        [Range(1, 30000, ErrorMessage ="Please enter a price between 1 and 30000")]
        [Required(ErrorMessage ="Please enter a price.")]
        public decimal? Price { get; set; }

        [Required(ErrorMessage ="Please enter a rating.")]
        [Range(1,5, ErrorMessage ="Please enter a rating between 1 and 5")]
        public int Rating { get; set; }
    }
}
