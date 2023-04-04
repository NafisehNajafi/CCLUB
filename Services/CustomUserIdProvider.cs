using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CCLUB.API.Services
{
    public class CustomUserIdProvider : IUserIdProvider
    {
        public string GetUserId(HubConnectionContext connection)
        {
            string mobile = connection.User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

            return mobile;
        }

        
    }
}
