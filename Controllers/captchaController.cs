
using BotDetect.Web;
using CClub.API.Models;
using CCLUB.API.Logic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.Text.Json;
using CCLUB.API.Services;

namespace CCLUB.API.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class captchaController : ControllerBase
    {
        public LoginService _LoginSrv;

        [HttpPost]
        public IActionResult Post([FromBody] CClub.API.Models.LoginStep1 value)
        {
            string userEnteredCaptchaCode = value.Captcha.UserEnteredCaptchaCode; //User entered this captcha
            string captchaId = value.Captcha.CaptchaId; //Captcha ID refer to picture ID
            bool agreement = true;//value.Agreement; //Does user accespt our agreement

        // create a captcha instance to be used for the captcha validation
            SimpleCaptcha Captcha = new SimpleCaptcha();

            // execute the captcha validation
            bool isHuman = Captcha.Validate(userEnteredCaptchaCode, captchaId);

            if (!agreement )
            {
                // aggrement validation failed; notify the frontend 
                // TODO: consider logging the attempt
                ResultMessage result = new ResultMessage() { Success=false , Message="برای ادامه نیاز است تا توافقنامه سایبان را قبول داشته باشید." ,ResultCode=-10 };
                return Content(JsonSerializer.Serialize(result));
            }

            if ( isHuman == false)
            {
                // save log in database 
                // captcha validation failed; notify the frontend 
                // TODO: consider logging the attempt
               // return Content("{\"success\":false ,\"message\":\"عبارت امنیتی را اشتباه وارد کرده اید \" }", "application/json; charset=utf-8");

                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = false, Message = "عبارت امنیتی نادرست است.", ResultCode = -30 }));

            }
            else if (agreement && isHuman)
            {
                //string validNo = "0";

                //validNo= _LoginSrv.ControlValidPhone(value.Mobile);
                ResultMessage validPhone=DataIntract.ControlValidPhone(value.Mobile);

                if (validPhone.ResultCode!=1)
                    return Content(JsonSerializer.Serialize(new ResultMessage() { Success = false, Message = validPhone.Message, ResultCode = -15 }));
                else
                {
                    // save log in database 
                    // save confirm Code in database
                    // SMSClient.Send();
                    //     SMSClient.SendConfirmationCode(value.Mobile, SMSClient.GenerateRandomUniqueNumber());
                    //DataIntract.UpdatePassword(value.Mobile, SMSClient.GenerateRandomUniqueNumber());
                    if (int.Parse(DataIntract.GetConfig("TestMode")) == 0)
                    {

                        DataIntract.SendConfirmationCodeAsync(value.Mobile.Trim(),false);
                    }

                    return Content(JsonSerializer.Serialize(new ResultMessage() { Success = true, Message = "ورود تائید شد.", ResultCode = 1 }));
                }
            }
            else
            {
                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = false, Message = "شرایط ورود تائید نشد.", ResultCode = -20 }));
             

            }
        }
    }
}
