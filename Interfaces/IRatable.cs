using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLearnLMS.Interfaces
{
    interface IRatable
    {
        void AddRating(int stars, string review);

        double GetAverageRating();

        int GetRatingCount();
    }
}
