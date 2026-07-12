using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLearnLMS.DTOs
{
    public record TopLearnerDto(
        int StudentId,
        string Username,
        double AverageProgress,
        int CompletedCoursesCount
    );
}
