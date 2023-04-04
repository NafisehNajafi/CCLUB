using CClub.API.Models;
using CCLUB.API.Helpers;
using CCLUB.API.Logic;
using fastJSON;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using static CCLUB.API.Models.ExternalModels;

namespace CCLUB.API.Controllers.v1
{
    [ApiController]
    [Route("/api/[controller]")]
    public class loginController : ControllerBase
    {
        [HttpPost("sendconfirmation/{mobile}", Name = "SendConfirmation")]
        public async Task<IActionResult> SendConfirmation(string mobile, bool isAndroid = false)
        {
            ResultMessage r = new ResultMessage();

            r = await DataIntract.SendConfirmationCodeAsync(mobile.Trim(), isAndroid, int.Parse(DataIntract.GetConfig("TestMode")) == 1);




            return Content(JSON.ToJSON(new ResultMessage<OtpModel>
            {
                Message = r.Message,
                ResultCode = r.ResultCode,
                Success = r.Success,
                Data = new OtpModel { Timer = int.Parse(r.Data) }
            }, new JSONParameters() { UseExtensions = false }));
        }



        [Authorize]
        [HttpPost("set-cust-login", Name = "SetCustomerLogin")]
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

        [HttpPost("is-valid-phone/{mobile}", Name = "IsValidPhoneV2")]
        public IActionResult IsValidPhone(string mobile)
        {
            ResultMessage PhoneControl = DataIntract.ControlValidPhone(mobile.Trim());
            string priod = DataIntract.GetConfig("RequestAgainSMSSeconds");
            //return Content(JsonSerializer.Serialize(new ResultMessage<OtpModel> { Success = PhoneControl.ResultCode == 1, Message = PhoneControl.Message, ResultCode = PhoneControl.ResultCode, Data = new OtpModel() { Timer = int.Parse(PhoneControl.Data), Period = int.Parse(priod) } }));
            return Content(JsonSerializer.Serialize(new ResultMessage { Success = PhoneControl.ResultCode == 1, Message = PhoneControl.Message, ResultCode = PhoneControl.ResultCode, Data = PhoneControl.Data }));

        }


        [Authorize]
        [HttpPost("activate-account", Name = "ActivateAccount")]
        public async Task<IActionResult> ActivateAccount([FromBody] ActiveAccountParam activationParam)
        {
            ContentItem messageContent = new ContentItem();
            try
            {
                int resultCode = 0;

                ResultMessage r = new ResultMessage();
                bool successResult = false;
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;



                if (!PersianDate.ValidateParsianDate(activationParam.Birthday))
                {
                    resultCode = -10;

                    messageContent = await DataIntract.GetContentByKey(mobile, "invalid_birthday");
                    throw new ArgumentException("تاریخ تولد معتبر نیست!");
                }

                if (activationParam.Agent != null && activationParam.Agent.Value > 0)
                {
                    bool isValidAgentCode = await DataIntract.IsValidAgentCode(mobile, activationParam.Agent);

                    if (!isValidAgentCode)
                    {
                        resultCode = -20;
                        messageContent = await DataIntract.GetContentByKey(mobile, "invalid_agent");
                        throw new ArgumentException("کد معرف نادرست است!");

                    }
                }
                bool isAllowded = await DataIntract.HasAlowdedToCallAPI(mobile, 1);
                if (!isAllowded)
                {
                    resultCode = -30;
                    messageContent = await DataIntract.GetContentByKey(mobile, "activated_overtry");
                    throw new ArgumentException("تلاش بیش از اندازه!");

                }



                ShahkarResponse shahkarResponse = await ExternalAPI.Shahkar(new Models.ExternalModels.ShahkarResquest
                { mobile = mobile, nationalID = activationParam.IdNumber });

                if (shahkarResponse.isValid == false)
                {
                    messageContent = await DataIntract.GetContentByKey(mobile, "invalid_shahkar");
                    if (shahkarResponse.success == true)
                    {
                        messageContent = await DataIntract.GetContentByKey(mobile, "invalid_shahkar");
                        resultCode = -40;

                        throw new ArgumentException("شماره موبایل و کد ملی تطابق ندارد!");
                    }
                    else
                    {
                        messageContent = await DataIntract.GetContentByKey(mobile, "no_response_shahkar");
                        resultCode = -50;
                        throw new ArgumentException("سرویس قطع است");

                    }

                }


                NationalCodeResponse nationalResponse = await ExternalAPI.NationalCode(new NationalCodeRequest
                { birthDate = activationParam.Birthday.Replace("/", ""), nationalID = activationParam.IdNumber });

                if (nationalResponse.success == true)
                {
                    int i = await DataIntract.SetActivation(mobile, 1, activationParam.Birthday
                        , nationalResponse.firstName, nationalResponse.lastName, nationalResponse.fatherName, nationalResponse.alive, activationParam.IdNumber
                        , activationParam.Agent);

                    if (i > 0) { successResult = true; messageContent = await DataIntract.GetContentByKey(mobile, "activated_account_success"); }

                }
                else
                {
                    resultCode = -60;
                    messageContent = await DataIntract.GetContentByKey(mobile, "invalid_sabt_api");
                    throw new ArgumentException(mobile, "رد درخواست");
                    //messageContent = await DataIntract.GetContentByKey(mobile, "invalid_sabt_api");
                }





                //We need to implement--------------->Call Shahkar + Sabt

                //var response =await ExternalAPI.NationalCode(new Models.ExternalModel.NationalCodeRequest { birthDate = activationParam.Birthday , nationalID=activationParam.IdNumber});


                //if (1 == 2) //shahkar
                //{


                //    messageContent = await DataIntract.GetContentByKey(mobile, "invalid_shahkar");

                //    string ShahkarResult = "";//------->call api from here

                //    DataIntract.InsertShahkarResult(mobile, ShahkarResult);
                //}

                //else if (1==2) //sabt
                //{ 

                //    messageContent = await DataIntract.GetContentByKey(mobile, "invalid_sabt_api");
                //}

                //else if (1==1)
                //{
                //    successResult = await DataIntract.SetActivation(mobile, true, activationParam.Agent, activationParam.Birthday);
                //    if (successResult) messageContent = await DataIntract.GetContentByKey(mobile, "activated_account_success");
                //}



                return Content(fastJSON.JSON.ToJSON(new ResultMessage<ContentItem>
                {
                    Success = successResult,
                    Data = messageContent,
                    Message = "درخواست فعال سازی حساب شما ارسال شد.",
                    ResultCode = 1
                }, new JSONParameters() { UseExtensions = false }));
            }

            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage<ContentItem>
                {
                    Success = false,
                    Message = ex.Message.ToString(),
                    Data = messageContent,
                    ResultCode = -10
                }, new JSONParameters() { UseExtensions = false }));

            }
        }

    }
}
