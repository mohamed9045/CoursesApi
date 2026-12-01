using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoursesApi.Models
{
    public class Course
    {
        [Key]
        public int ID { get; set; }

        [Column("Crs_name")]
        [MaxLength(50)]
        public string? Crs_name { get; set; }

        [Column("crs_desc")]
        [MaxLength(150)]
        public string? Crs_desc { get; set; }

        public int? Duration { get; set; }
    }
}