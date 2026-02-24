using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLearnLMS.Models
{
    public class Course
    {
        public int courseId { get; set; }
        public string courseName { get; set; }
        public decimal coursePrice { get; set; }
        public double courseDuration { get; set; }
        public Course() { }

    }
}
