using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace SmartLearnLMS.Models
{
    public class Lessons
    {
        [Key]
        public int LessonId { get; set; }

        public int ModuleId { get; set; } // FK to CourseModule

        public string Title { get; set; }
       // public string Content { get; set; }

        //public string VideoUrl { get; set; }

        public int OrderIndex { get; set; }

        public double DurationHours { get; set; }

        //Navigation to CourseModules
        public CourseModules Module { get; set; }
    }
}
