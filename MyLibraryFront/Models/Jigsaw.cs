using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyLibraryFront.Models
{
    public class Jigsaws
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Brand { get; set; }
        public int Pieces { get; set; }
        public bool Finished { get; set; }
        public string? Owner { get; set; }
    }
}
