using CClub.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CCLUB.API.HubPoint.Clients
{
    public interface IMessageClient
    {
        Task ToClientMessage(Message message);

        Task ToClientNotificationCount(int Count);

        Task ToClientNotification(ClientNotification notification);

        Task SetNotificationUnreadFlag(int NotificationRef);
    }
}
