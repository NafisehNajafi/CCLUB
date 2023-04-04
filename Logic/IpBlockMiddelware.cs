using Microsoft.AspNetCore.Http;
using System.Net;
using System.Threading.Tasks;

namespace CCLUB.API.Logic
{
    public class IpBlockMiddelware
    {
        private readonly RequestDelegate _next;
        //private readonly IIpBlockingService _blockingService;
        public IpBlockMiddelware(RequestDelegate next)
        {
            _next = next;
            //_blockingService = blockingService;
        }
        public async Task Invoke(HttpContext context)
        {
            var remoteIp = context.Connection.RemoteIpAddress;
            var isBlocked = DataIntract.IsBlocked("","",remoteIp!.ToString());// _blockingService.IsBlocked(remoteIp!);
            if (isBlocked)
            {
                context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                return;
            }
            await _next.Invoke(context);
        }

        public interface IIpBlockingService
        {
        }
    }
}
