using System.ComponentModel.DataAnnotations;

namespace Lab6.Models
{
    public class Movie
    {
        [Key]
        public int Id { get; set; }
        [Required (ErrorMessage = "Tytuł filmu jest wymagany")][MaxLength(50, ErrorMessage = "Tytuł filmu nie może przekraczać 50 znaków")]
        public string Title { get; set; }

        [UIHint("LongText")] [Required (ErrorMessage = "Opis filmu jest wymagany")]
        public string Description { get; set; }

        [UIHint("Stars")]
        [Range(1, 5, ErrorMessage = "Ocena filmu musi być liczbą pomiędzy 1 a 5")]
        public int Rating { get; set; }
        public Genre Genre { get; set; }
        public string? TrailerLink { get; set; }
    }
}
