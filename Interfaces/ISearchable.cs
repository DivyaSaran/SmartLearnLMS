using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLearnLMS.Interfaces
{
    interface ISearchable
    {
        bool MatchesSearch(string searchWord);

        string GetSearchSummary();
    }
}
