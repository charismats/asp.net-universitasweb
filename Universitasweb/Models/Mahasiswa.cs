using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Universitasweb.Models
{
    [Table("mahasiswa")]
    public class Mahasiswa
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string? Nama { get; set; }
        [Required]
        public string?  NIM { get; set; }
        [Required]
        public int Semester { get; set; }
        [Required]
        public float IPK { get; set; }
    }
}
