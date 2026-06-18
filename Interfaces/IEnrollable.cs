using SmartLearnLMS.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLearnLMS.Interfaces
{
    interface IEnrollable
    {
        void Enroll(Student student);

        void Drop(Student student);

        bool canEnroll(Student student);

        int GetAvailableSeats(Student student);
    }
}
