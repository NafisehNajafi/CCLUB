using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CClub.API.Models;
using CCLUB.API.HubPoint;
using CCLUB.API.HubPoint.Clients;
using CCLUB.API.Logic;
using DinkToPdf.Contracts;
using fastJSON;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace CCLUB.API.Controllers
{
    [Route("/api/[controller]")]
    public class hubController : ControllerBase
    {
        private readonly IConverter _converter;

        private readonly IWebHostEnvironment _webHostEnvironment;

        private readonly IHubContext<MessageHub, IMessageClient> _chatHub;

        public hubController(IConverter converter, IWebHostEnvironment webHostEnvironment, IHubContext<MessageHub, IMessageClient> chatHub)
        {
            _webHostEnvironment = webHostEnvironment;
            _converter = converter;
            _chatHub = chatHub;
        }

        //       {
        //  "Token": "8D1A956AF1CB4428ADDAEAB32A16F0C6",
        //  "Mobile": "09125608740",
        //  "MessageBody": "Body message is here!"
        //}


      

        [HttpPost("send-message-to-user", Name = "SendMessageToUser")]
        public async Task<IActionResult> SendMessageToUser([FromBody] AdminMessage message)
        {
            try
            {
              //  string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                string Token = await DataIntract.GetAdminToken();

                if (message.Token != null && message.Token == Token && message.Mobile.Length < 12)
                {

                    MessageHub hub = new MessageHub();

                    // await hub.SendAdminMessage(message.Mobile.Trim(), message.MessageBody);
                    //                   await _chatHub.Clients.User(message.Mobile).SendAsync(message);
                    Message clientMessage = new Message {Body = message.MessageBody };



                    await _chatHub.Clients.User(message.Mobile).ToClientMessage(clientMessage);
                   // await _chatHub.Clients.All.ReceiveMessage(message);

                    return Content(JsonSerializer.Serialize(new ResultMessage { Success = true, Message = "ارسال شد!", ResultCode = 200 }));
                }
                else
                {
                    return Content(JsonSerializer.Serialize(new ResultMessage { Success = false, Message = "توکن معتبر نیست!", ResultCode = -1 }));
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        [HttpPost("send-notification-to-user", Name = "SendNotificationToUser")]
        public async Task<IActionResult> SendNotificationToUser([FromBody] AdminNotification notify)
        {
            try
            {
                //  string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                string Token = await DataIntract.GetAdminToken();

                if (notify.Token != null && notify.Token == Token && notify.Mobile.Length < 12)
                {

                    MessageHub hub = new MessageHub();

                    ResultMessage r= await DataIntract.InsertNotification(notify);

                    int InsertedID = r.ResultCode;


                    ClientNotification clientMessage = new ClientNotification {ID= InsertedID, Title=notify.Title , Message=notify.Message , Type=notify.Type};

                    if (notify.Mobile.Length < 3 && int.Parse(notify.Mobile)==-1)
                        await _chatHub.Clients.All.ToClientNotification(clientMessage);
                    else

                    await _chatHub.Clients.User(notify.Mobile).ToClientNotification(clientMessage);
                    // await _chatHub.Clients.All.ReceiveMessage(message);

                    return Content(JsonSerializer.Serialize(new ResultMessage { Success = true, Message = "ارسال شد!", ResultCode = 200 }));
                }
                else
                {
                    return Content(JsonSerializer.Serialize(new ResultMessage { Success = false, Message = "توکن معتبر نیست!", ResultCode = -1 }));
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [Authorize]
        [HttpPost("get-notification-list", Name = "GetNotificationList")]
        public async Task<IActionResult> GetNotificationList()
        {

            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<Notification> notificationList = await DataIntract.GetNotificationList(mobile, 1000);

               // return Content(JsonSerializer.Serialize(notificationList));
                return Content(JSON.ToJSON(new ResultMessage<List<Notification>> { Success = true, Data = notificationList, Message = "", ResultCode = notificationList.Count }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(JSON.ToJSON(new ResultMessage<List<Notification>> { Success = false, Data = null, Message = "", ResultCode = 0 }, new JSONParameters() { UseExtensions = false }));
            }
        }


        [Authorize]
        [HttpPost("get-notification-count", Name = "GetNotificationCount")]
        public async Task<IActionResult> GetNotificationCount()
        {

            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                int notificationCount = await DataIntract.GetNotificationCount(mobile,-1,true);

                return Content(JSON.ToJSON(new ResultMessage<int> { Success = true, Data = notificationCount, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(JSON.ToJSON(new ResultMessage<int> { Success = false, Data = 0, Message = "خطا در فراخوانی تعداد پیام", ResultCode =- 1 }, new JSONParameters() { UseExtensions = false }));
            }
        }


        [Authorize]
        [HttpPost("set-read-flat-notification/{NotificationRef}", Name = "SetReadFladNotification")]
        public async Task<IActionResult> SetReadFladNotification(int NotificationRef)
        {

            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                bool notiySetFlag = await DataIntract.SetReadFladNotification(mobile, NotificationRef);

                return Content(JSON.ToJSON(new ResultMessage<bool> { Success = true, Data = notiySetFlag, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(JSON.ToJSON(new ResultMessage<bool> { Success = false, Data = false, Message = "خطا در ثبت حالت پیام", ResultCode = -1 }, new JSONParameters() { UseExtensions = false }));
            }
        }

        [Authorize]
        [HttpPost("set-read-flag-notification/{NotificationRef}", Name = "SetReadFlagNotification")]
        public async Task<IActionResult> SetReadFlagNotification(int NotificationRef)
        {

            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                bool notiySetFlag = await DataIntract.SetReadFladNotification(mobile, NotificationRef);

                return Content(JSON.ToJSON(new ResultMessage<bool> { Success = true, Data = notiySetFlag, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(JSON.ToJSON(new ResultMessage<bool> { Success = false, Data = false, Message = "خطا در ثبت حالت پیام", ResultCode = -1 }, new JSONParameters() { UseExtensions = false }));
            }
        }


        #region Firebase
        [Authorize]
        [HttpPost("get-firebase-token/{securityKey}", Name = "GetFirebaseToken")]
        public async Task<IActionResult> GetFirebaseToken(string securityKey)
        {

            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;
                if (securityKey == "62A4732DB4DDD13B562D5C182399F") {
                    return Content(Helpers.GoogleOAuthUtility.CreateJwtForFirebaseMessaging());
                }
                else
                {
                    return Content(JsonSerializer.Serialize(new ResultMessage { Success = false, Message = "کلید امنیتی معتبر نیست!", ResultCode = -1 }));
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }




        [Authorize]
        [HttpPost("set-notification-fcm-token/{token}", Name = "SetNotificationFCMToken")]
        public async Task<IActionResult> SetNotificationFCMToken(string token)
        {

            try
            {
               
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

    
                ResultMessage r = await DataIntract.SetFirebaseToken(mobile,token);
    
                if (r.Success)
                    return Content(JsonSerializer.Serialize(new ResultMessage() { Success = true, Message = "توکن ذخیره شد.", ResultCode = 10 }));
                else
                    //  
                    return Content(JsonSerializer.Serialize(new ResultMessage() { Success = false, Message = "خطا در ذخیره توکن", ResultCode =-1 }));

            }

            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }


        }




        #endregion
    }


}
