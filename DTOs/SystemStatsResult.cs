using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLearnLMS.DTOs
{
    public record SystemStatsResult(
        int TotalStudents,
        int TotalInstructors,
        int TotalCourses,
        int TotalEnrollments,
        int ActiveEnrollments,
        int CompletedEnrollments,
        double SystemWideAverageProgress,
        double AvgEnrollmentsPerStudent,
        double AvgStudentsPerCourse
    );


}
