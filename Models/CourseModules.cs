using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartLearnLMS.Models
{
    public class CourseModules
    {
        [Key]
        public int ModuleID { get; set; }

        public int CourseID { get; set; } // FK to Course

        [Required]
        [MaxLength(100)]
        public string Title { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        public int OrderIndex { get; set; }

        public double DurationHours { get; set; }

        //Navigation
        public Course Course { get; set; }
        public List<Lessons> Lessons { get; set; } = new List<Lessons>();



    }
}
