using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLearnLMS.DTOs
{
    public record CategoryMetricsDto(
         string Category,
         int CourseCount,
         int TotalEnrollments,
         double AverageProgress,
         double AverageRating
     );
}
