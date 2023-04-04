using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CClub.API.Models;
using CCLUB.API.HubPoint.Clients;
using CCLUB.API.Logic;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace CCLUB.API.HubPoint
{
    //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Authorize]
    public class MessageHub:Hub<IMessageClient>
    {
        public async Task<ResultMessage> ToServerMessage( string message) //Recieve messages from clients
        {
            string mobile = Context.User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

             ResultMessage r =await DataIntract.InsertHubClientMessage(mobile, "", message);

            return r;
            
        }

        public async Task GetNotificationCount() //Recieve messages from clients
        {
            string mobile = Context.User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

            int r = await DataIntract.GetNotificationCount(mobile, -1,true);

            await Clients.Users(mobile).ToClientNotificationCount(r);



        }

      
        public async Task SetNotificationUnreadFlag(int NotificationRef)
        {
            string mobile = Context.User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

           await DataIntract.SetReadFladNotification(mobile, NotificationRef);
        }



    }
}
