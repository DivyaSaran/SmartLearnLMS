using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Xml.Linq;

namespace SmartLearnLMS.Models
{
    public class Enrollment
    {
        public string username {  get; set; }
        public int courseID {  get; set; }
        public DateTime dateOfEnrollment { get; set; }
        public decimal courseProgress { get; set; }

        public Enrollment(string usrname, int courseId) 
        {
            username = usrname;
            courseID = courseId;
            dateOfEnrollment = DateTime.Now;
            courseProgress = 0;
        }

        public override string ToString()
        {
            return $"(Username: {username},  Course ID: {courseID}, Date Of Enrollment: {dateOfEnrollment}, Course Progress: {courseProgress})";
        }

    }
}
