using Microsoft.Extensions.Configuration;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CCLUB.API.Logic
{
    public static class SMSClient
    {

        public static int GenerateRandomUniqueNumber()
        {
            Random rnd = new Random();
           
            int dice = rnd.Next(10000, 99999);   // creates a number between 1 and 6
            int realDice = dice;
            //TODO:check dice not exist in database 
            // while (!CheckDBDice(dice))
            // {
            //    realDice = dice;
            //  }

            return realDice;
        }

     
        //public static void Send()
        //{

        //    RestClient client = new RestClient("http://172.16.30.24:9090/api/sms");
        //    RestRequest request = new RestRequest("Default", Method.POST);
        //    request.AddJsonBody(
        //        new
        //        {
        //            recipient = "09125608740",
        //            text = "WEBSERVICE TEST IS OK!",
        //            key= "NLY7BTw6DdQ4gUU"
        //        }); //
        //    var response = client.Execute(request);
        //}

        public  static async Task<string> SendConfirmationCode(string Recipient , int code ,bool UseAndroidHaskkey)
        {

            //
            //RestClient client = new RestClient("http://172.16.30.24:9090/api/sms");
           //string SMSServerIP= new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("GeneralConfigs")["SMSServer"].ToString();
           
           // string SMSKey = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build().GetSection("GeneralConfigs")["SMSKey"].ToString();

            string SMSServerIP = DataIntract.GetConfig("SMSServer");
            string SMSKey = DataIntract.GetConfig("SMSKey");
            string HashKey=UseAndroidHaskkey ? DataIntract.GetConfig("AndroidSMSHashKey").ToString() : DataIntract.GetConfig("PWASMSHashKey") + code.ToString();
            string ServerURI = SMSServerIP + "/api/sms";
            RestClient client = new RestClient(ServerURI);
            RestRequest request = new RestRequest("Default");
            request.Method = Method.Post;
            request.AddJsonBody(
                new
                {
                    recipient = Recipient,
                    text = "باشگاه مشتریان سایه سمن (سایبان)" + (char)13 + "کد ورود:"+ new String(' ', 1) + code.ToString() +(char)13 +(char)13 + HashKey ,
                    key = SMSKey
                    
                }); //
            
            //try
            //{
                //var response = await client.GetAsync(request);//client.Execute(request);
                var response = await client.PostAsync(request);
            //}
            //catch (Exception ex)
            //{
              // Console.WriteLine(ex.Message);
           // }

            return response.StatusCode.ToString();
           // return null;
        }



        


    }

}
