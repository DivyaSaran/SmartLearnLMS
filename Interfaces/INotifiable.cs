using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLearnLMS.Interfaces
{
    interface INotifiable
    {
        void SendNotification(string message);

        List<INotifiable> GetNotificationHistory();
    }
}
