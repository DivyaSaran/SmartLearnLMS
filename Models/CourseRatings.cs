using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SmartLearnLMS.Models
{
    public class CourseRatings
    {
        [Key]
        public int ratingId { get; set; }
        public int studentId { get; set; }
        public int courseId { get; set; }

        [Column("ratedDate")]
        public DateTime ratedDate { get; set; }
        public int rating { get; set; }

        public string review { get; set; }
    }
}
