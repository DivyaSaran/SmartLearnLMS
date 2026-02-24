using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLearnLMS.Models
{
    public class Course
    {
        public int courseId { get; set; }
        public string courseName { get; set; }

        public string courseCategory { get; set; }
        public decimal coursePrice { get; set; }
        public double courseDuration { get; set; }
        
        public override string ToString()
        {
            return $"\n Course ID :{courseId}, Course Name : {courseName}, Course Category : {courseCategory}," +
                $"Course Price : {coursePrice}, Course Duration : {courseDuration}";
        }


    }
}
