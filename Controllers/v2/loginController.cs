using CClub.API.Models;
using CCLUB.API.Logic;
using fastJSON;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace CCLUB.API.Controllers.v2
{
    [ApiController]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class loginController : ControllerBase
    {
        [MapToApiVersion("2.0")]
        [HttpPost("sendconfirmation", Name = "SendConfirmationV2")]
        public async Task<IActionResult> SendConfirmation([FromBody] OtpRequest otp)
        {
            ResultMessage r=new ResultMessage();
       
            r = await DataIntract.SendConfirmationCodeAsync(otp.Mobile.ToString().Trim(), otp.AndroidFormat, int.Parse(DataIntract.GetConfig("TestMode")) == 1);

           int period= int.Parse(await DataIntract.GetConfigAsync("RequestAgainSMSSeconds"));
            return Content(fastJSON.JSON.ToJSON(new ResultMessage<OtpModel> { Message=r.Message, ResultCode=r.ResultCode, Success=r.Success,
                Data=new OtpModel { Timer = int.Parse(r.Data), Period = period } },new JSONParameters() { UseExtensions = false }));
        }

        //[MapToApiVersion("2.0")]
        //[Authorize(Policy = "ShouldNotBlocked")]
        //[HttpPost("getprofile/{type}", Name = "GetProfileV2")]
        //public IActionResult GetProfile(int type)
        //{
        //    string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

        //    //string mobile = "09125608740";

        //    var dt = DataIntract.GetProfile(mobile, type == 1 ? Models.Enum.ProfileType.General : (type == 2 ? Models.Enum.ProfileType.Contact : Models.Enum.ProfileType.Preview));

        //    return Content(JsonSerializer.Serialize(dt));



        //}

        [MapToApiVersion("2.0")]
        [Authorize]
        [HttpPost("set-cust-login", Name = "SetCustomerLoginV2")]
        public IActionResult SetCustomerLogin()
        {
            string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

            //string mobile = "09125608740";

            bool i = DataIntract.SetCustLogin(mobile);

            if (i)
            {

                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = true, Message = "ورود با موفقیت تائید شد", ResultCode = 10 }));
            }
            else
            {
                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = false, Message = "خطا در ورود به سامانه", ResultCode = -10 }));
            }


        }

        
    }
}
