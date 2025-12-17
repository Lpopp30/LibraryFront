using System.ComponentModel.DataAnnotations;


namespace MyLibraryFront.Models
{
    public class books
    {
        [Key]
        public int Id { get; set; }
        public string? Titel { get; set; }
        public string? Writer { get; set; }
        public int Date { get; set; }
        public string? Genre { get; set; }
        public string? Series { get; set; }
        public int? SeriesNumber { get; set; }
        public Decimal? Rating { get; set; }
        public int Pages { get; set; }
        public string? Owner { get; set; }
        public int? CoverId { get; set; }

    }
}
