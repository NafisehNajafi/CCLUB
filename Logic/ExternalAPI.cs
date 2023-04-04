using fastJSON;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

using static CCLUB.API.Models.ExternalModels;

namespace CCLUB.API.Logic
{
    public static class ExternalAPI
    {
        public static async Task<NationalCodeResponse> NationalCode(NationalCodeRequest nationalCodeRequest)
        {
            RestResponse response = new RestResponse();
            NationalCodeResponse sabtResp = new NationalCodeResponse();
            int maxTry = 0;
            bool testMode = int.Parse(DataIntract.GetConfig("SatPayTestMode")) > 0;
        Recal:
            try
            {


                nationalCodeRequest.birthDate = nationalCodeRequest.birthDate.Replace("/", "");
                string APIKey = testMode ? DataIntract.GetConfig("SatAPIKeyTest") : DataIntract.GetConfig("SatAPIKey");

                var client = new RestClient("https://micro.satpay.ir/api/open-banking/v1/national-code/inquiry");

                var request = new RestRequest();

                //request.AddQueryParameter("apikey", APIKey);
                //request.AddQueryParameter("appname", "sayeban");
                request.AddHeader("apikey", APIKey);
                if (testMode) request.AddHeader("appname", "sayeban-app"); else request.AddHeader("appname", "sayeban");
                request.AddHeader("Content-Type", "application/json");

                request.AddBody(nationalCodeRequest);
                //request.AddJsonBody(JSON.ToJSON(nationalCodeRequest));


                response = await client.PostAsync(request);

                var obj = JSON.ToDynamic(response.Content);

                if (obj.status == "successed")
                {
                    if (obj.description.nationalIdentityInquiry.transactionState == "SUCCESS")
                    {
                        var restOBJ = obj.description.nationalIdentityInquiry.respObject;
                        sabtResp.firstName = restOBJ.firstName;
                        sabtResp.lastName = restOBJ.lastName;
                        sabtResp.fatherName = restOBJ.fatherName;
                        sabtResp.birthDate = restOBJ.birthDate;
                        sabtResp.alive = restOBJ.alive;
                        sabtResp.success = true;


                    }
                    else
                    {
                        sabtResp.success = false;
                    }


                }
                else if (obj.status == "failed")
                {
                    if (obj.description.statusCode == "401" && maxTry < 1) { await RefreshSatpayToken(); maxTry++; goto Recal; }
                    sabtResp.success = false;
                    sabtResp.message = obj.description.message;
                }
                else
                {
                    sabtResp.success = false;

                }

                DataIntract.InsertAPILog("national-code", JSON.ToJSON(nationalCodeRequest, new JSONParameters() { UseExtensions = false }), JSON.ToJSON(response.Content, new JSONParameters() { UseExtensions = false }), "");


            }
            catch (System.Net.Http.HttpRequestException netex)
            {
                if (netex.StatusCode == HttpStatusCode.Unauthorized && maxTry < 1) { await RefreshSatpayToken(); maxTry++; goto Recal; }
            }
            catch (Exception ex)
            {
                DataIntract.InsertAPILog("national-code", JSON.ToJSON(nationalCodeRequest, new JSONParameters() { UseExtensions = false }), "-", ex.Message.ToString());

            }

            return sabtResp;



        }

        private static bool NestedDictIteration(Dictionary<string, object> nestedDict, string targetKey, string targetValue)
        {
            foreach (string key in nestedDict.Keys)
            {
                Console.WriteLine(key);


                if (nestedDict.ContainsKey(targetKey))
                {
                    return nestedDict[targetKey].ToString() == targetValue;
                }
                else
                {
                    object nextLevel = nestedDict[key];
                    if (nextLevel == null)
                    {
                        continue;
                    }

                    return NestedDictIteration((Dictionary<string, object>)nextLevel, targetKey, targetValue);
                }
            }
            return false;
        }
        public static async Task<ShahkarResponse> Shahkar(ShahkarResquest shahkarRequest)
        {
            ShahkarResponse shahkarResp = new ShahkarResponse();
            RestResponse response = new RestResponse();
            bool testMode = int.Parse(DataIntract.GetConfig("SatPayTestMode")) > 0;
            int maxTry = 0;
        Recal:

            try
            {



                string APIKey = testMode ? DataIntract.GetConfig("SatAPIKeyTest") : DataIntract.GetConfig("SatAPIKey");
                //string APIKey = DataIntract.GetConfig("SatAPIKeyTest");

                var client = new RestClient("https://micro.satpay.ir/api/open-banking/v1/shahkar/inquiry");

                var request = new RestRequest();

                //request.AddQueryParameter("apikey", APIKey);
                //request.AddQueryParameter("appname", "sayeban");
                request.AddHeader("apikey", APIKey);
                //request.AddHeader("appname", "sayeban-app");
                if (testMode) request.AddHeader("appname", "sayeban-app"); else request.AddHeader("appname", "sayeban");
                request.AddHeader("Content-Type", "application/json");

                request.AddBody(shahkarRequest);
                //request.AddJsonBody(JSON.ToJSON(nationalCodeRequest));


                //shahkarResp = await client.PostAsync<ShahkarResponse>(request);
                response = await client.PostAsync(request);



                var obj = JSON.ToDynamic(response.Content);

                if (obj.status == "successed")
                {
                    shahkarResp.success = true;

                    shahkarResp.isValid = response.Content.Contains("isValid\":true") ? true : false;


                }
                else if (obj.status == "failed")
                {
                    if (obj.description.statusCode == "401" && maxTry < 1) { await RefreshSatpayToken(); maxTry++; goto Recal; }
                    shahkarResp.success = true;
                    shahkarResp.isValid = false;
                    shahkarResp.message = obj.description.message;
                }
                else
                {
                    shahkarResp.success = false;
                    shahkarResp.isValid = false;
                }




                DataIntract.InsertAPILog("shahkar", JSON.ToJSON(shahkarRequest, new JSONParameters() { UseExtensions = false }), JSON.ToJSON(shahkarResp, new JSONParameters() { UseExtensions = false }), "");




            }
            catch (System.Net.Http.HttpRequestException netex)
            {
                if (netex.StatusCode == HttpStatusCode.Unauthorized && maxTry < 1) { await RefreshSatpayToken(); maxTry++; goto Recal; }
            }
            catch (Exception ex)
            {
                DataIntract.InsertAPILog("shahkar", JSON.ToJSON(shahkarRequest, new JSONParameters() { UseExtensions = false }), "-", ex.Message.ToString());

            }

            return shahkarResp;


        }



        public static async Task RefreshSatpayToken()
        {
            ShahkarResponse shahkarResp = new ShahkarResponse();
            RestResponse response = new RestResponse();
            try
            {
                bool testMode = int.Parse(DataIntract.GetConfig("SatPayTestMode")) > 0;
                string APIKey = testMode ? DataIntract.GetConfig("SatRefreshTokenTest") : DataIntract.GetConfig("SatRefreshToken");
                //string APIKey = DataIntract.GetConfig("SatAPIKeyTest");

                var client = new RestClient("https://micro.satpay.ir/api/oauth/refresh-token");

                var request = new RestRequest();


                //request.AddQueryParameter("apikey", APIKey);
                //request.AddQueryParameter("appname", "sayeban");
                //request.AddHeader("apikey", APIKey);
                ////request.AddHeader("appname", "sayeban-app");
                //request.AddHeader("appname", "sayeban");
                request.AddHeader("Content-Type", "application/json");
                if (testMode) request.AddHeader("appname", "sayeban-app"); else request.AddHeader("appname", "sayeban");
                request.AddBody(new refreshTokenRequest { refreshAPIkey = APIKey });
                //request.AddJsonBody(JSON.ToJSON(nationalCodeRequest));


                //shahkarResp = await client.PostAsync<ShahkarResponse>(request);
                response = await client.PostAsync(request);


                var obj = JSON.ToDynamic(response.Content);

                if (obj.status == "successed")
                {
                    var newAPIKey = obj.description.APIkey.APIkey;
                    var newRefreshKey = obj.description.APIkey.refreshAPIkey;

                    if (testMode)
                    {
                        await DataIntract.SetConfigAsync("SatRefreshTokenTest", newRefreshKey);
                        await DataIntract.SetConfigAsync("SatAPIKeyTest", newAPIKey);
                    }
                    else
                    {
                        await DataIntract.SetConfigAsync("SatRefreshToken", newRefreshKey);
                        await DataIntract.SetConfigAsync("SatAPIKey", newAPIKey);
                    }
                }
                //else if (obj.status == "failed")
                //{
                //    shahkarResp.success = true;
                //    shahkarResp.isValid = false;
                //    shahkarResp.message = obj.description.message;
                //}
                //else
                //{
                //    shahkarResp.success = false;
                //    shahkarResp.isValid = false;
                //}









            }
            catch (Exception ex)
            {
                throw ex;

            }




        }



    }
}


