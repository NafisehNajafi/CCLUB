using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CClub.API.Models;
using JetBrains.Annotations;
using Microsoft.AspNetCore.Mvc;


using RestSharp;

namespace CCLUB.API.Logic
{

    public class IPGClient
    {

        public static async Task<TokenResult> GenerateToken(string TerminalID, string ResNum, string Amount, string UserMobile, string CallbackURL, string APIKey)
        {
            try
            {

                RestClient client = new RestClient("https://tga.refahbon.com/dev/api/ipg/");
                RestRequest request = new RestRequest("ipgForOther");
                request.Method = Method.Post;
                request.AddJsonBody(
                    new
                    {
                        TerminalId = TerminalID,
                        ResNum = ResNum,
                        Amount = Amount,
                        MobileNo = UserMobile,
                        CallbackUrl = CallbackURL

                    }); //
                request.AddHeader("api-key", APIKey);

                var response = await client.ExecuteAsync(request);

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    return JsonSerializer.Deserialize<TokenResult>(response.Content);

                else
                    return new TokenResult();
            }
            catch (Exception ex)
            {
                throw ex;
                System.Diagnostics.Debug.WriteLine(ex.Message);
                //return new TokenResult();
            }

        }


        public static async Task<PaymentVerificationResult> PaymentVerification(PaymentCallback payment)
        {
            RestClient client = new RestClient("https://tga.refahbon.com/dev/api/");
            RestRequest request = new RestRequest("VarifyTokenOthers");
            request.Method = Method.Post;
            string keyapi = DataIntract.GetConfig("APIKEY").ToString();
            request.AddHeader("Api-key", keyapi);
            request.AddHeader("Content-Type", "application/json");

            request.RequestFormat = DataFormat.Json;
            //request.Parameters.Clear();
            request.AddJsonBody(
                new
                {
                    State = payment.State,
                    ResNum = payment.ResNum,
                    RefNum = payment.RefNum,
                    CustomerRefNum = payment.CustomerRefNum,
                    MID = payment.MID,
                    redirectURL = payment.redirectURL,
                    TraceNo = payment.TraceNo,
                    CardMaskPan = payment.CardMaskPan,
                    transactionAmount = payment.transactionAmount

                }); //
            var response =await client.GetAsync(request);

            PaymentVerificationResult verifyResult = new PaymentVerificationResult();
            verifyResult.StatusDescription = response.StatusDescription;
            verifyResult.Content = response.Content;
            verifyResult.StatusCode = response.StatusCode;


            return verifyResult;
        }

        public static async Task<string> RefreshKey()
        {
            StoreValueResult r = DataIntract.ReadValue("RefreshKey");

            //DateTime myDate = DateTime.ParseExact(r.InsetedDateTime, "yyyy-MM-dd HH:mm:ss,fff",
            //                           System.Globalization.CultureInfo.InvariantCulture);


            if (r.value==null || r.value.Length <=0 || (r.value.Length > 0 && (DateTime.Now - r.InsertedDateTime).TotalMinutes > 1440))
            {
                RestClient client = new RestClient("https://api.satpay.ir/satapi/v1/");
                RestRequest request = new RestRequest("RefreshKey");
                string Token = DataIntract.GetConfig("Token").ToString();
                string Secret = DataIntract.GetConfig("Secret").ToString();



                request.RequestFormat = DataFormat.Json;
                //request.Parameters.Clear();
                request.AddJsonBody(
                    new
                    {
                        Token = Token,
                        Secret = Secret

                    }); //


                var response =await client.PostAsync(request);

                /// var serializerOptions = new JsonSerializerOptions();
                //serializerOptions.Converters.Add(new DynamicJsonConverter());
                //  var json = JsonSerializer.Deserialize <dynamic>(response.Content);

                dynamic jsonResponse = Newtonsoft.Json.JsonConvert.DeserializeObject(response.Content);

                if (jsonResponse.Message != null && jsonResponse.Message == "Done !")
                {
                    DataIntract.StoreValue("RefreshKey", jsonResponse.Response.ApiKey.ToString());
                    return jsonResponse.Response.ApiKey;
                }
                else
                {
                    return "";
                }

            }
            else 
            {
                return r.value;
            }
        }

        private static async Task< ResultMessage> ICStart(string APIKEY,string NationalNumber , string  Mobile)
        {
            ResultMessage r = new ResultMessage();
            RestClient client = new RestClient("https://api.satpay.ir/satapi/v1/");
            RestRequest request = new RestRequest("ic_start");

            request.AddHeader("api_key", APIKEY);
            request.AddHeader("IP", "188.0.240.50");
            //  request.AddHeader("IP", "127.0.0.1");

            request.RequestFormat = DataFormat.Json;
            //request.Parameters.Clear();
            request.AddJsonBody(
                new
                {
                    NationalNumber = NationalNumber,
                    Mobile = Mobile

                }); //



            var response = await client.PostAsync(request);

            /// var serializerOptions = new JsonSerializerOptions();
            //serializerOptions.Converters.Add(new DynamicJsonConverter());
            //  var json = JsonSerializer.Deserialize <dynamic>(response.Content);



            dynamic jsonResponse = Newtonsoft.Json.JsonConvert.DeserializeObject(response.Content);

            if (jsonResponse.Message != null && jsonResponse.Message == "Done!")
            {
                // return jsonResponse.Response.trackId;

                return new ResultMessage { Data = jsonResponse.Response.response.data, Success = true, ResultCode = 10 };
            }
            else
            {
                return  new ResultMessage { Message=jsonResponse.Error.Message, Success = false, ResultCode = -1 };
            }

        }

        private static async Task<string> ICValidate(string APIKEY , string ICStartData,string NationalNumber, string Mobile , string Code)
        {
            string Token = DataIntract.GetConfig("CreditToken").ToString();
            RestClient client = new RestClient("https://api.satpay.ir/satapi/v1/");
            RestRequest request = new RestRequest("ic_Validate");

            request.AddHeader("api_key", APIKEY);
             request.AddHeader("IP", "188.0.240.50");

            request.RequestFormat = DataFormat.Json;
            //request.Parameters.Clear();
            request.AddJsonBody(
                new
                {
                    Token_Ic = ICStartData,
                    Code = Code,
                    NationalNumber= NationalNumber,
                    Token= Token,
                    Mobile= Mobile

                }); //



            var response =await client.PostAsync(request);

            /// var serializerOptions = new JsonSerializerOptions();
            //serializerOptions.Converters.Add(new DynamicJsonConverter());
            //  var json = JsonSerializer.Deserialize <dynamic>(response.Content);



            dynamic jsonResponse = Newtonsoft.Json.JsonConvert.DeserializeObject(response.Content);

            if (jsonResponse.Message != null && jsonResponse.Message == "Done!")
            {
                // return jsonResponse.Response.trackId;
                return jsonResponse.Response.response.data;
            }
            else
            {
                return "";
            }

        }

        private static async Task<ResultMessage> ICStatus(string APIKEY , string Data, string NationalNumber )
        {
      
            
            string Token = DataIntract.GetConfig("CreditToken").ToString();
            RestClient client = new RestClient("https://api.satpay.ir/satapi/v1/ic_status/");
            RestRequest request = new RestRequest("json");
            request.AddHeader("api_key", APIKEY);
            request.AddHeader("IP", "188.0.240.50");
            request.RequestFormat = DataFormat.Json;
            //request.Parameters.Clear();
            request.AddJsonBody(
                new
                {
                    
                    Code = Data,
                    NationalNumber = NationalNumber,
                    Token = Token,

                }); //



            var response =await client.PostAsync(request);

            /// var serializerOptions = new JsonSerializerOptions();
            //serializerOptions.Converters.Add(new DynamicJsonConverter());
            //  var json = JsonSerializer.Deserialize <dynamic>(response.Content);



            dynamic jsonResponse = Newtonsoft.Json.JsonConvert.DeserializeObject(response.Content);

            if (jsonResponse.Message != null && jsonResponse.Message == "Done!")
            {
                // return jsonResponse.Response.trackId;
                return new ResultMessage { Data = jsonResponse.Response.response.data.ToString(), Success = true , Message="" };
            }
            else if (jsonResponse.Error.Message.ToString().Length > 0)
            {
                return new ResultMessage { Message = jsonResponse.Error.Message.ToString() , Success = false };
            }
            else
            {
                return new ResultMessage { Message = "خطا در اعتبار سنجی!", Success = false };
            }

        }

        private static async Task<string> ICStatusPDF(string APIKEY, string Data, string NationalNumber)
        {
            //string APIKEY = RefreshKey();
            //ICValidate(APIKEY, NationalNumber, Mobile,Code);
            string Token = DataIntract.GetConfig("CreditToken").ToString();
            RestClient client = new RestClient("https://api.satpay.ir/satapi/v1/");
            RestRequest request = new RestRequest("ic_status");
            request.AddHeader("api_key", APIKEY);
            request.AddHeader("IP", "188.0.240.50");
            request.RequestFormat = DataFormat.Json;
            //request.Parameters.Clear();
            request.AddJsonBody(
                new
                {

                    Code = Data,
                    NationalNumber = NationalNumber,
                    Token = Token,

                }); //



            var response = await client.PostAsync(request);

            /// var serializerOptions = new JsonSerializerOptions();
            //serializerOptions.Converters.Add(new DynamicJsonConverter());
            //  var json = JsonSerializer.Deserialize <dynamic>(response.Content);



            dynamic jsonResponse =  Newtonsoft.Json.JsonConvert.DeserializeObject(response.Content);

            if (jsonResponse.Message != null && jsonResponse.Message == "Done!")
            {
                // return jsonResponse.Response.trackId;
                return jsonResponse.Response.response.data.reportLink.ToString();
            }
            else
            {
                return "";
            }

        }


        public static async Task<ResultMessage> SendVerificationCode(string NationalNumber, string Mobile)
        {
            
            string APIKEY =await RefreshKey();

             ResultMessage r=await ICStart(APIKEY, NationalNumber, Mobile);

            if (r.Success)
            {
                await DataIntract.InsertICStart(NationalNumber, Mobile, r.Data);
            }


            return r;

        }

        public static async Task<ResultMessage> FireProcess(string NationalNumber ,string Mobile ,string Code )
        {

            string APIKEY = await RefreshKey();
            string ICStartData = DataIntract.GetICStart(NationalNumber, Mobile);
           await ICValidate(APIKEY , ICStartData, NationalNumber, Mobile, Code);
            
          ResultMessage JSONDataResult= await ICStatus(APIKEY, ICStartData, NationalNumber);
            if (JSONDataResult.Success)
            {
                string PDFurl =await  ICStatusPDF(APIKEY, ICStartData, NationalNumber);
                int i= DataIntract.InsertCreditStatus(JSONDataResult.Data, PDFurl, NationalNumber, Mobile, "00");
                return new ResultMessage { Success = true, Message = "در حال پردازش اعتبارسنجی" , ResultCode=i};
            }
            else
            {
                return JSONDataResult;

            }
        }

        

    }
}