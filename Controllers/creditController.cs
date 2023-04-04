using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Abp.Json;
using CClub.API.Models;
using CCLUB.API.Helpers;
using CCLUB.API.Logic;
using CCLUB.API.Models;
using DinkToPdf.Contracts;
using fastJSON;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using PersianTools.Core;
using RestSharp;

namespace CCLUB.API.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class creditController : ControllerBase
    {
        private readonly IConverter _converter;

        private readonly IWebHostEnvironment _webHostEnvironment;

        private IConfiguration _config;
        public creditController(IConverter converter, IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
            _converter = converter;
        }



        #region CheckCredit

        [Authorize]
        [HttpGet("credit-payment", Name = "credit-payment")]
        public async Task<IActionResult> CreditPayment()
        {

            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                IPG ipg = await DataIntract.GetIPG(mobile);

                string callbackurl = "";

                if (Debugger.IsAttached)
                    callbackurl = string.Format("http://localhost:44836/{0}", ipg.CallbackUrl);
                else
                    callbackurl = string.Format("https://club.sayesaman.com/app/{0}", ipg.CallbackUrl);

                TokenResult token = await IPGClient.GenerateToken(ipg.TerminalID, ipg.ResNum, ipg.Amount, ipg.MobileNo, callbackurl, ipg.APIKey);

                return Content(JsonSerializer.Serialize(token));

            }
            catch (Exception ex)
            {
                throw ex;
            }

            // Logic.Utilities.Html2Print();
            //return Ok("YES!");

        }

        [HttpPost("payment-result", Name = "PaymentResult")]
        public async Task<IActionResult> PaymentResult([FromForm] PaymentCallback callbackInfo)
        {

            try
            {
                int r = await DataIntract.SaveIPGResult(callbackInfo);

                if (callbackInfo.RefNum != null && callbackInfo.TraceNo != null)
                {
                    // string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                    // List<PurchaseRecordsOverview> purchaseitems = await DataIntract.GetPurchaseRecords(mobile);


                    if (r > 0)
                    {
                        PaymentVerificationResult VerificationResult = await IPGClient.PaymentVerification(callbackInfo);

                        var objContent = JsonSerializer.Deserialize<PaymentVerificationResultContent>(VerificationResult.Content);

                        dynamic d = JObject.Parse(VerificationResult.Content);
                        var m = d.Response; var l = m.Ok;




                        var persianDateTime = new PersianDateTime(DateTime.Now);

                        string TranDate = persianDateTime.TimeOfDay.Hours + ":" + persianDateTime.TimeOfDay.Minutes + ":" + persianDateTime.TimeOfDay.Seconds + " " + persianDateTime.ShamsiDate +
                        await DataIntract.SaveIPGVerifyResult(callbackInfo.ResNum, callbackInfo.RefNum, callbackInfo.CustomerRefNum, VerificationResult.StatusDescription, VerificationResult.Content, (bool)l ? 1 : 0);

                        if (Debugger.IsAttached)
                            return Redirect(string.Format("http://localhost:44821/ui/credit-result?state=1&ResNum={0}&RefNum={1}&CustomerRefNum={2}&TraceNo={3}&MID={4}&CardMaskPan={5}&Amount={6}&TranDate={7}", callbackInfo.ResNum, callbackInfo.RefNum, callbackInfo.CustomerRefNum, callbackInfo.TraceNo, callbackInfo.MID, callbackInfo.CardMaskPan, callbackInfo.transactionAmount, TranDate));
                        else
                            return Redirect(string.Format("https://club.sayesaman.com/ui/credit-result?state=1&ResNum={0}&RefNum={1}&CustomerRefNum={2}&TraceNo={3}&MID={4}&CardMaskPan={5}&Amount={6}&TranDate={7}", callbackInfo.ResNum, callbackInfo.RefNum, callbackInfo.CustomerRefNum, callbackInfo.TraceNo, callbackInfo.MID, callbackInfo.CardMaskPan, callbackInfo.transactionAmount, TranDate));
                    }
                }


                if (Debugger.IsAttached)
                    return Redirect("http://localhost:44821/ui/credit-result?State=0");
                else
                    return Redirect("https://club.sayesaman.com/ui/credit-result?State=0");

            }
            catch (Exception ex)
            {
                return Redirect("http://localhost:44821/ui/credit/credit-result?State=0");

                //throw ex;
            }
        }


        [Authorize]
        [HttpPost("send-credit-confirmation-code", Name = "SendCreditConfirmationCode")]
        public async Task<IActionResult> SendCreditConfirmationCode()
        {

            ResultMessage r = new ResultMessage();
            r.Success = false;
            r.Message = "خطا در ارسال پیامک تائید!";

            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                if (await DataIntract.HasCreditPayment(mobile) != 1)
                {
                    r.Success = false;
                    r.Message = "امکان اعتبارسنجی تا 24 ساعت مسدود است.";
                    return Content(JsonSerializer.Serialize(r));
                }

                List<PreviewKeyData> pdata = DataIntract.GetProfilePreview(mobile);
                string NationalCode = pdata.ToList().Where(n => n.KeyName == "NationalCode").First().keyData.ToString();



                if (NationalCode == null || NationalCode.Length < 10)
                {
                    r.Success = false;
                    r.Message = "کد ملی شما معتبر نمی باشد . لطفاً ابتدا کد ملی خود را در پروفایل تصحیح کنید.";
                    r.ResultCode = -1;
                }
                else
                {
                    ResultMessage result = await IPGClient.SendVerificationCode(NationalCode, mobile);

                    if (result.Success && result.Data.Length > 5)
                    {
                        r.Success = true;
                        r.Message = "پیامک حاوی کد تائید اعبتارسنجی برای شما ارسال شد.";
                        r.ResultCode = 10;
                    }
                    else if (!result.Success)
                    {
                        r = result;
                    }
                    else
                    {
                        r.Success = false;
                        r.Message = "خطا در ارسال کد تائیدیه اعتبارسنجی!";
                        r.ResultCode = -1;
                    }


                }


                return Content(JsonSerializer.Serialize(r));

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [Authorize]
        [HttpPost("run-credit/{code}", Name = "RunCredit")]
        public async Task<IActionResult> RunCredit(string Code)
        {
            ResultMessage r = new ResultMessage();
            r.Success = false;
            r.Message = "خطا در ارسال پیامک تائید!";

            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<PreviewKeyData> pdata = DataIntract.GetProfilePreview(mobile);
                string NationalCode = pdata.ToList().Where(n => n.KeyName == "NationalCode").First().keyData.ToString();

                if (NationalCode == null || NationalCode.Length < 10)
                {
                    r.Success = false;
                    r.Message = "کد ملی شما معتبر نمی باشد . لطفاً ابتدا کد ملی خود را در پروفایل تصحیح کنید.";
                    r.ResultCode = -1;
                }
                else
                {
                    ResultMessage i = await IPGClient.FireProcess(NationalCode, mobile, Code);


                    if (i.ResultCode > 0 && i.Success)
                    {
                        r.Success = true;
                        r.Message = "اعتبارسنجی انجام شد.";
                        r.ResultCode = 10;
                    }
                    else
                    {
                        r = i;
                    }


                }

                return Content(JsonSerializer.Serialize(r));

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [Authorize]
        [HttpPost("has-credit-payment", Name = "HasCreditPayment")]
        public async Task<IActionResult> HasCreditPayment()
        {
            ResultMessage r = new ResultMessage();
            r.Success = false;
            r.Message = "خطا در دریافت وضعیت پرداخت!";

            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                int state = await DataIntract.HasCreditPayment(mobile);


                r.Data = state.ToString();
                r.Success = true;
                r.ResultCode = state;
                r.Message = "OK!";

                return Content(JsonSerializer.Serialize(r));

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [Authorize]
        [HttpPost("get-credit-status", Name = "GetCreditStatus")]
        public async Task<IActionResult> GetCreditStatus()
        {
            CreditStatus cs = new CreditStatus();

            try
            {


                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;
                cs = await DataIntract.GetCreditStatus(mobile);


            }
            catch (Exception ex)
            {

                //throw ex;
            }


            return Content(JsonSerializer.Serialize(cs));



        }


        #endregion

        #region MyAccount


        [Authorize]
        [HttpPost("get-my-accounting", Name = "GetMyAccounting")]
        public async Task<IActionResult> GetMyAccounting(int SectionID)
        {


            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;
                MyAccounting myAccount = await DataIntract.GetMyAccountingInfo(mobile);

                return Content(fastJSON.JSON.ToJSON(new ResultMessage<MyAccounting> { Success = true, Data = myAccount, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));





            }
            catch (Exception ex)
            {

                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }


        }


        #endregion

        #region IranKish

        [HttpPost("callback", Name = "CallBack")]
        public async Task<IActionResult> Callback([FromForm]  string transferResponse)
        {
           

            var baseDoamin = Debugger.IsAttached ? new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("GeneralConfigs")["LocalDomain"] : 
                new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("GeneralConfigs")["Domain"];
            int resultCode = 0;

            if (transferResponse == null) return Redirect(baseDoamin + "/ehraz/" + resultCode);
            // -> 0 خطا
            // -> 1 احراز
            // -> 2 اکانت
            try
            {
              
                var keyData = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("CreditKeys")["TJ"];
                
                

                //var tt = AFrameWork.Cryptography.MD5.Decrypt(Encoding.Unicode.GetString(items.HexStringToByteArray()), key).FromJsonString<Model.DesktopAuth.TransferResponse>();


                var enc = Encoding.Unicode.GetString(MD5.StringToByteArray(transferResponse));
                
                var r = MD5.Decrypt(enc, keyData); //Test MD5.Decryption

                var json=r.FromJsonString<TransferResponse>();

                resultCode = json.Result ==true ? 1 : 0;

                int i = await DataIntract.SaveRequestCredit(json.Mobile, 1, json.Result, transferResponse);



                var client = new RestClient("https://zomorod.irankish.com/Thh/general/GetPersonInformation");

                var request = new RestRequest();

                request.AddQueryParameter("key", keyData);
                request.AddQueryParameter("mobile", json.Mobile);
                GetPersonalInfoResponse response = await client.GetAsync<GetPersonalInfoResponse>(request);

                if (response.Status==true)
                DataIntract.SaveIdentityResult(json.Mobile, response.Result);


                //var client = new RestClient("https://zomorod.irankish.com/thh/Home/DesktopAuth");


                //var request = new RestRequest();
            }
            catch (Exception ex)
            {
                DataIntract.SaveResponse("", ex.ToString());
                
            }
         
                return Redirect(baseDoamin + "/ehraz/" + resultCode);
        }

        [HttpPost("callback-loan", Name = "CallBackLoan")]
        public async Task<IActionResult> CallbackLoan([FromForm] string transferResponse)
        {
           

            var baseDoamin = Debugger.IsAttached ? new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("GeneralConfigs")["LocalDomain"] :
                new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("GeneralConfigs")["Domain"];
            int resultCode = 0;


            if (transferResponse == null) return Redirect(baseDoamin + "/ehraz/0");
            // -> 0 خطا
            // -> 1 احراز
            // -> 2 اکانت
            try
            {
                //int i = await DataIntract.SaveResponse("", transferResponse);
                var keyData = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("CreditKeys")["TJ"];



                //var tt = AFrameWork.Cryptography.MD5.Decrypt(Encoding.Unicode.GetString(items.HexStringToByteArray()), key).FromJsonString<Model.DesktopAuth.TransferResponse>();


                var enc = Encoding.Unicode.GetString(MD5.StringToByteArray(transferResponse));

                var r = MD5.Decrypt(enc, keyData); //Test MD5.Decryption

                var json = r.FromJsonString<TransferResponse>();

                resultCode = json.Result == true ? 1 : 0;
                int i = await DataIntract.SaveRequestCredit(json.TransferModel.mobile,2, json.Result, transferResponse);
                if (json.Result == true ) return Redirect(baseDoamin + "/loan/" + 2);
            }
            catch (Exception ex)
            {
                DataIntract.SaveResponse("", ex.ToString());
            }

            return Redirect(baseDoamin + "/ehraz/" + resultCode);
        }

        [Authorize]
        [HttpPost("do-bank-auth", Name = "DoBankAuth")]
        public async Task<IActionResult> DoBankAuth()
        {


            try
            {
             

                var keyData = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("CreditKeys")["TJ"];
                var baseDoamin = Debugger.IsAttached ? new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("GeneralConfigs")["ReopLocalDomain"] :
                    new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("GeneralConfigs")["RepoDomain"];

                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<PreviewKeyData> pdata = DataIntract.GetProfilePreview(mobile);
                string meliCode=pdata.Where(r => r.KeyName == "NationalCode").FirstOrDefault().keyData;
                //var obj = new Model.DesktopAuth.TransferModel()
                //{
                //    key = key,
                //    urlReferer = "https://dev.product-search.azkivam.com/dev-callback",
                //    //kind = "LoanAccount",
                //    mobile = "09359653223"
                //};

                var obj = new Models.TransferModel()
                {
                    key = keyData,
                    mobile = mobile,
                    //urlReferer = "https://club.sayesaman.com/bankauth/callback/bauth/" + mobile,
                    //urlReferer = "https://club.sayesaman.com/api/credit/callback" + mobile,
                    urlReferer = baseDoamin + "/api/credit/callback",
                    nationalCode = meliCode

                };


                var tt = obj.ToJsonString();

                string transferModel = Convert.ToHexString(Encoding.Unicode.GetBytes(MD5.Encrypt(tt, keyData)));

                //var r = MD5.Decrypt(MD5.Encrypt(tt, keyData), keyData); //Test MD5.Decryption


                //var client = new RestClient("https://zomorod.irankish.com/thh/Home/DesktopAuth");


                //var request = new RestRequest();
                //string trasnferJSONstring = string.Format("{{\"channel\": \"Sayeban\",\"transferModel\": \"{0}\" }}", transferModel);

                //DesktopAuthModel desktopAuthModel = new DesktopAuthModel() { channel = "Sayeban", transferModel = transferModel };


                //request.AddJsonBody(desktopAuthModel);
                //request.AddHeader("Content-Type", "application/json");

                //var response = await client.PostAsync(request);

             



                return Content(fastJSON.JSON.ToJSON(new ResultMessage<string> { Success = true, Data= transferModel, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));





            }
            catch (Exception ex)
            {

                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }


        }


        [Authorize]
        [HttpPost("passed-ehraz", Name = "PassedEhraz")]
        public async Task<IActionResult> PassedEhraz()
        {


            try
            {

                var  keyData = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("CreditKeys")["TJ"];



                //const string keyData = "Sayeban__SsdDSsosse!__!T@W";

                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;


              

                var client = new RestClient("https://zomorod.irankish.com/Thh/general/GetPersonEhraz");

                var request = new RestRequest();

                request.AddQueryParameter("key", keyData);
                request.AddQueryParameter("mobile", mobile);
                var response = await client.GetAsync< EhrazResponse>(request);

                //{\"NationalCodeEncEncode\":null,\"Status\":false,\"ResponseCode\":0,\"Message\":null,\"Amount\":0,\"Result\":false}

                //response.Result = false;
                //response.Status = false;
                return Content(fastJSON.JSON.ToJSON(new ResultMessage<EhrazResponse> { Success = true, Data = response, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));





            }
            catch (Exception ex)
            {

                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }


        }




        [Authorize]
        [HttpPost("create-bank-account", Name = "CreateBankAccount")]
        public async Task<IActionResult> CreateBankAccount()
        {


            try
            {
                var baseDoamin = Debugger.IsAttached ? new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("GeneralConfigs")["ReopLocalDomain"] :
                   new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("GeneralConfigs")["RepoDomain"];

                var keyData = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("CreditKeys")["TJ"];



                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;


                var obj = new Models.AccountTransferModel()
                {
                    key = keyData,
                    urlReferer = baseDoamin+"/api/credit/callback-loan",
                    //urlReferer = "https://club.sayesaman.com/bankauth/callback/cacc/" + mobile,
                    //urlReferer = "https://club.sayesaman.com/api/credit/callback" + mobile,
                    kind = "LoanAccount",
                    mobile=mobile

                };


                var tt = obj.ToJsonString();

                string transferModel = Convert.ToHexString(Encoding.Unicode.GetBytes(MD5.Encrypt(tt, keyData)));

                //var r = MD5.Decrypt(MD5.Encrypt(tt, keyData), keyData); //Test MD5.Decryption


                //var client = new RestClient("https://zomorod.irankish.com/thh/Home/DesktopAuth");


                //var request = new RestRequest();
                //string trasnferJSONstring = string.Format("{{\"channel\": \"Sayeban\",\"transferModel\": \"{0}\" }}", transferModel);

                //DesktopAuthModel desktopAuthModel = new DesktopAuthModel() { channel = "Sayeban", transferModel = transferModel };


                //request.AddJsonBody(desktopAuthModel);
                //request.AddHeader("Content-Type", "application/json");

                //var response = await client.PostAsync(request);




                return Content(fastJSON.JSON.ToJSON(new ResultMessage<string> { Success = true, Data = transferModel, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));





            }
            catch (Exception ex)
            {

                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }


        }


        [Authorize]
        [HttpPost("get-bank-account", Name = "GetBankAccount")]
        public async Task<IActionResult> GetBankAccount()
        {


            try
            {

                var keyData = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("CreditKeys")["TJ"];



                //const string keyData = "Sayeban__SsdDSsosse!__!T@W";

                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;




                var client = new RestClient("https://zomorod.irankish.com/Thh/general/GetPersonLoanAccount");

                var request = new RestRequest();

                request.AddQueryParameter("key", keyData);
                //request.AddQueryParameter("mobile", mobile);
               request.AddQueryParameter("mobile", "09359653223");
                //var response = await client.GetAsync(request);
                AccountStateResponse response = await client.GetAsync<AccountStateResponse>(request);

                if (response.Status==true)
                DataIntract.saveBankCard(mobile, response.Result.AccountNumber, response.Result.CardNumber);

                //{\"NationalCodeEncEncode\":null,\"Status\":false,\"ResponseCode\":0,\"Message\":null,\"Amount\":0,\"Result\":false}

                return Content(fastJSON.JSON.ToJSON(new ResultMessage<AccountStateResponse> { Success = true, Data = response, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));





            }
            catch (Exception ex)
            {

                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }


        }


        [Authorize]
        [HttpPost("get-request-credit", Name = "GetRequestCredit")]
        public async Task<IActionResult> GetRequestCredit()
        {

            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                CreditRequestResult creditRequestList = await DataIntract.GetRequestCredit(mobile);


                return Content(JSON.ToJSON(new ResultMessage<CreditRequestResult> { Success = true, Data = creditRequestList, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }



        }


        [Authorize]
        [HttpPost("save-request-credit/{step}/{isSuccess}/{responseString}", Name = "SaveRequestCredit")]
        public async Task<IActionResult> SaveRequestCredit(int step , bool isSuccess , string responseString)
        {

            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

               int i = await DataIntract.SaveRequestCredit(mobile,step,isSuccess,responseString);


                return Content(JSON.ToJSON(new ResultMessage<int> { Success = true, Data = i, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }



        }

        //BNK.GetRequestCredit

        //bnk.InsertRequestCredit


        #endregion

    }
}
