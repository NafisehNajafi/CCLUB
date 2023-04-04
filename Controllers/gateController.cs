using System;

using System.Text.Json;
using System.Threading.Tasks;
using CClub.API.Models;

using Microsoft.AspNetCore.Mvc;


namespace CCLUB.API.Controllers
{

    [Route("/api/[controller]")]
    public class gateController : ControllerBase
    {
        [HttpPost("is-connected", Name = "IsConnected")]
        public async Task<IActionResult> IsConnected()
        {
            try
            {
   
                    return Content(JsonSerializer.Serialize(new ResultMessage { Success = true, Message = "Connected", ResultCode = 1 }));
             
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


    }
}
