using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Threading.Tasks;
using AngleSharp.Io;
using System.Xml.Linq;
using Castle.MicroKernel.Util;
using CClub.API.Models;
using CCLUB.API.Models;
using Dapper;
using Ganss.XSS;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc;
using GreenDonut;
using Microsoft.AspNetCore.Http.HttpResults;
using BotDetect;

namespace CCLUB.API.Logic
{
    public static class HttpContextExtensions
    {


        public static IPAddress GetRemoteIPAddress(this HttpContext context, bool allowForwarded = true)
        {
            if (allowForwarded)
            {
                string header = (context.Request.Headers["CF-Connecting-IP"].FirstOrDefault() ?? context.Request.Headers["X-Forwarded-For"].FirstOrDefault());
                if (IPAddress.TryParse(header, out IPAddress ip))
                {
                    return ip;
                }
            }
            return context.Connection.RemoteIpAddress;
        }
    }

    public static class DataIntract
    {
        public static IEnumerable<IDictionary> QueryEx(IDbConnection conn, string sql, object argSet = null)
        {
            var result = conn.Query(sql, argSet, null, true, null, commandType: CommandType.StoredProcedure) as IEnumerable<IDictionary<string, object>>;
            return result.Select(r => r.Distinct().ToDictionary(d => d.Key, d => d.Value));
        }

        static string connString = Startup.StaticConfig.GetConnectionString("DefaultConnection");

        #region Validation



        public static ResultMessage ControlValidPhone(string MobileNo)  //AuthUsers authUser
        {
           ResultMessage result = new ResultMessage();
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    string sQuery = "[sms].[ControlValidPhone]";
                    con.Open();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Mobile", MobileNo);
                    result = con.Query<ResultMessage>(sQuery, param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                   // result = con.ExecuteScalar<ResultMessage>(sQuery, param, commandType: CommandType.StoredProcedure);


                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result;


        }

        public static async Task<IsValidPhoneResult> IsValidPhone(string Mobile)
        {
            IsValidPhoneResult result = new IsValidPhoneResult();
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    // string sQuery = "[gnr].[CheckReqCount]";
                    string sQuery = "[sms].[IsValidPhone]";
                    con.Open();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Mobile", Mobile);

                    var r = await con.QueryAsync<IsValidPhoneResult>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return r.FirstOrDefault();


                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result;

        }

        #endregion

        #region Log

        


        public static bool InsertAPILog(string APIname, string Request, string Response , string Error)
        {
            int result = 0;
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {
                  
                    string sQuery = "LOG.InsertAPILog";
                    con.Open();

                    DynamicParameters param = new DynamicParameters();

                    param.Add("@APINAME", APIname);
                    param.Add("@REQUEST", Request);
                    param.Add("@RESPONSE", Response);
                    param.Add("@ERROR", Error);

                    result = con.ExecuteScalar<int>(sQuery, param, commandType: CommandType.StoredProcedure);


                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result > 0;

        }



        public static bool InsertAuthLog(string IP, string Username, string Token, string Mobile, string Status)  //AuthUsers authUser
        {
            int result = 0;
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {
                    //@IP , @USERNAME , @TOKEN, @MOBILE
                    string sQuery = "prm.InsertAuthLog";
                    con.Open();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@IP", IP);
                    param.Add("@USERNAME", Username);
                    param.Add("@TOKEN", Token);
                    param.Add("@MOBILE", Mobile);
                    param.Add("@Status", Status);



                    result = con.ExecuteScalar<int>(sQuery, param, commandType: CommandType.StoredProcedure);


                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result > 0;

        }


        public static async Task<bool> HasAlowdedToCallAPI(string mobile, int apiRef)
        {
            int r = 0;

            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "prm.HasAlowToCallAPI";
                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Mobile", mobile);
                    param.Add("@APIRef", apiRef);


                    r = await con.ExecuteScalarAsync<int>(sQuery, param, commandType: CommandType.StoredProcedure);

                }

                return r > 0;


            }
            catch (Exception ex)
            {
                throw ex;
            }



        }

        public static bool InsertShahkarResult(string Mobile, string Result) 
        {
            int result = 0;
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {
                    //@IP , @USERNAME , @TOKEN, @MOBILE
                    string sQuery = "log.InsertShahkarResult";
                    con.Open();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MOBILE", Mobile);
                    param.Add("@RESULT", Result);




                    result = con.ExecuteScalar<int>(sQuery, param, commandType: CommandType.StoredProcedure);


                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result > 0;

        }

        

        #endregion

        #region Login
        public static async Task<ResultMessage> SendConfirmationCodeAsync(string Mobile, bool IsAndroid, bool Simulator=true)
        {
            ResultMessage r = new ResultMessage();
            try
            {
                OtpFirewall otpfirewall =await DataIntract.CouldSendConfirmationAsync(Mobile);
                IsValidPhoneResult isValidPhone= await DataIntract.IsValidPhone(Mobile);
                if (isValidPhone.IsMobileFormatCorrect && isValidPhone.IsOurCustomer && !isValidPhone.IsDupplicated)
                {
                    if (otpfirewall.Overflowed)
                    {
                        r.Message = "تعداد دفعات ارسال پیامک بیش از حد مجاز است.";
                        r.Success = false;
                        r.ResultCode = -1;
                        r.Data = "0";
                    }
                    else if (!otpfirewall.Overflowed && otpfirewall.YouNeedWait < 1)
                    {
                        int code = SMSClient.GenerateRandomUniqueNumber();

                        if (Simulator)
                            //await SMSClient.SendConfirmationCode(Mobile, code, IsAndroid);
                            code = 50511;
                        else
                            await SMSClient.SendConfirmationCode(Mobile, code, IsAndroid);

                        r = DataIntract.UpdatePassword(Mobile, code);
                        r.Message = "پیامک ارسال شد";
                        r.ResultCode = 1;


                    }

                    else if (!otpfirewall.Overflowed && otpfirewall.YouNeedWait > 0)
                    {

                        r.Message = string.Format("ثانیه منتظر بمانید سپس تلاش کنید {0}.", otpfirewall.YouNeedWait);
                        r.Success = false;
                        r.ResultCode = -2;
                        r.Data = otpfirewall.YouNeedWait.ToString();
                    }
                }
                else
                {
                    r.Message = string.Format("شماره موبایل نامعتبر است", otpfirewall.YouNeedWait);
                    r.Success = false;
                    r.ResultCode = -3;
                    r.Data = "0";
                }

                    return r; 
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }



        public static async Task<int> GetWaitTime(string mobile)
        {
            int r = 0;
       
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "sms.GetWaitTime";
                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);


                    r = await con.ExecuteScalarAsync<int>(sQuery, param, commandType: CommandType.StoredProcedure);

                }

                return r;


            }
            catch (Exception ex)
            {
                throw ex;
            }



        }


        public static ResultMessage UpdatePassword(string MobileNo, int Password)  //AuthUsers authUser
        {
            ResultMessage result = new ResultMessage();
            result.Success = false;
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    string sQuery = "[sms].[UpdatePassword]";
                    con.Open();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", MobileNo);
                    param.Add("@OTP", Password);



                     result = con.Query<ResultMessage>(sQuery, param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    result.Success = true;

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result;

        }

        public static async Task<OtpFirewall> CouldSendConfirmationAsync(string Mobile)
        {
            OtpFirewall result  = new OtpFirewall();
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    // string sQuery = "[gnr].[CheckReqCount]";
                    string sQuery = "[sms].[SMSFirewall]";
                    con.Open();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Mobile", Mobile);

                    var r = await con.QueryAsync<OtpFirewall>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return r.FirstOrDefault();

                   
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result;

        }

        public static bool IsBlocked(string Mobile="", string Signature="", string IP="")
        {
            int result = 0;
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    string sQuery = "[prm].[IsBlocked]";
                    con.Open();

                    DynamicParameters param = new DynamicParameters();
                  if (Mobile.TrimEnd().Length > 0)  param.Add("@Mobile", Mobile);
                    if (Signature.TrimEnd().Length > 0) param.Add("@Signature", Signature);
                    if (IP.TrimEnd().Length > 0) param.Add("@IP", IP);

                    result = con.ExecuteScalar<int>(sQuery, param, commandType: CommandType.StoredProcedure);


                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result > 0;

        }
      

        public static bool logToken(string mobile, string Signature, string token ,DateTime expiration, string platform)
        {
            int result = 0;
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    string sQuery = "[prm].[LogToken]";
                    con.Open();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Mobile", mobile);
                    param.Add("@Token", token);
                    param.Add("@Expiration", expiration);
                    param.Add("@Signature", Signature);
                    param.Add("@Platform", platform);


                    result = con.ExecuteScalar<int>(sQuery, param, commandType: CommandType.StoredProcedure);


                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result > 0;

        }

        public static IEnumerable<IDictionary> GetProfileIDIC(string Mobile)
        {
            IEnumerable<IDictionary> r;
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    string sQuery = "[gnr].[GetCustData]";

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", Mobile);

                    r = QueryEx(con, sQuery, param);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return r;

        }


        public static List<KeyData> GetProfile(string Mobile, Models.Enum.ProfileType ProfileType)
        {
            List<KeyData> r = new List<KeyData>();
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {
                    string sQuery = "";

                    if (ProfileType == Models.Enum.ProfileType.Contact)
                        sQuery = "[gnr].[GetCustData_Contact]";
                    else if (ProfileType == Models.Enum.ProfileType.General)
                        sQuery = "[gnr].[GetCustData_General]";
                    else if (ProfileType == Models.Enum.ProfileType.Preview)
                        sQuery = "[gnr].[getCustData_Preview]";

                    con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", Mobile);

                    r = con.Query<KeyData>(sQuery, param, commandType: CommandType.StoredProcedure).ToList();

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                //throw ex;
            }


            return r;

        }


        public async static Task<List<KeyDataV2>> GetProfile(string Mobile)
        {
            List<KeyDataV2> r = new List<KeyDataV2>();
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {
                    string sQuery = "[gnr].[getProfile]";

                    con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", Mobile);

                    var result = await con.QueryAsync<KeyDataV2>(sQuery, param, commandType: CommandType.StoredProcedure);
                    r=result.ToList();
                     

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                //throw ex;
            }


            return r;

        }


        public static List<PreviewKeyData> GetProfilePreview(string Mobile)
        {
            List<PreviewKeyData> r = new List<PreviewKeyData>();
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    string sQuery = "[gnr].[getCustProfile]";

                    con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", Mobile);

                    r = con.Query<PreviewKeyData>(sQuery, param, commandType: CommandType.StoredProcedure).ToList();

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                //throw ex;
            }


            return r;

        }

        public static ResultMessage SetProfile(string Mobile, string EditedData)
        {
            var sanitizer = new HtmlSanitizer();
            int r = 0;
            ResultMessage result = new ResultMessage();
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    string sQuery = "[gnr].[InsertCustomerEditValueV2]";
                    con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@mobile", Mobile);
                    param.Add("@EditedDataJson", sanitizer.Sanitize(EditedData));
                    r = (int)con.ExecuteScalar(sQuery, param, commandType: CommandType.StoredProcedure);

                }


            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                // throw ex;
            }
            finally
            {
                if (r > 0) result.Success = true;
            }


            return result;
        }


        public static ResultMessage SetProfile(string Mobile, string KeyName, string KeyData, int KeyID)
        {
            int r = 0;
            ResultMessage result = new ResultMessage();
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    string sQuery = "[gnr].[InsertCustomerEditValue]";
                    con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@mobile", Mobile);
                    param.Add("@KeyName", KeyName);
                    param.Add("@KeyData", KeyData);
                    param.Add("@KeyID", KeyID);

                    r = (int)con.ExecuteScalar(sQuery, param, commandType: CommandType.StoredProcedure);

                }


            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                // throw ex;
            }
            finally
            {
                if (r > 0) result.Success = true;
            }


            return result;
        }


        public static bool SetCustLogin(string Mobile)
        {
            int r = 0;
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    string sQuery = "[gnr].[SetCustomerLogin]";
                    con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", Mobile);


                    r = (int)con.ExecuteScalar(sQuery, param, commandType: CommandType.StoredProcedure);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return r > 0;
        }


        ///[gnr].[getCustData_Preview]


        #endregion

        #region Token
        public static async Task<ResultMessage<RefreshToken>> SetToken(RefreshToken refreshToken)
        {
            int r = 0;
            ResultMessage<RefreshToken> result = new ResultMessage<RefreshToken>();
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    string sQuery = "prm.InsertToken";
                    con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", refreshToken.Mobile);
                    param.Add("@RefreshToken", refreshToken.Token);
                    param.Add("@ExpirDate", refreshToken.ExpiryDate);
                    param.Add("@AddedDate", refreshToken.AddedDate);
                    param.Add("@JWtID", refreshToken.JwtId);

                    r = await con.ExecuteScalarAsync<int>(sQuery, param, commandType: CommandType.StoredProcedure);

                }


            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                // throw ex;
            }
            finally
            {
                if (r > 0) result.Success = true;
            }


            return result;
        }




        public static async Task<RefreshToken> GetToken(string refreshToken)
        {
            // Task<PanelInfo> result;
            //  PanelInfo result = new PanelInfo();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[prm].[GetToken]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@RefreshToken", refreshToken);


                    var result = await con.QueryAsync<RefreshToken>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList().Count > 0 ?
                     result.ToList()[0] : null;

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }



        public static bool setTokenAsUsed(string refreshToken)
        {
            int r = 0;
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    string sQuery = "[prm].[setTokenAsUsed]";
                    con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@RefreshToken", refreshToken);


                    r = (int)con.ExecuteScalar(sQuery, param, commandType: CommandType.StoredProcedure);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return r > 0;
        }

        public static bool setTokenAsRevoked(string refreshToken)
        {
            int r = 0;
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    string sQuery = "[prm].[setTokenAsRevoked]";
                    con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@RefreshToken", refreshToken);


                    r = (int)con.ExecuteScalar(sQuery, param, commandType: CommandType.StoredProcedure);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return r > 0;
        }


      
        #endregion

        public static bool SetVerified(string Mobile)
        {
            int r = 0;
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    string sQuery = "[gnr].[SetCustIsVerified]";
                    con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@PhoneNumber", Mobile);


                    r = (int)con.ExecuteScalar(sQuery, param, commandType: CommandType.StoredProcedure);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return r > 0;
        }

        public static bool GetVerified(string Mobile)
        {
            bool r = false;
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    string sQuery = "[gnr].[GetCustIsVerified]";
                    con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@PhoneNumber", Mobile);


                    r = (bool)con.ExecuteScalar(sQuery, param, commandType: CommandType.StoredProcedure);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return r;
        }


        #region Config

        public static string GetConfig(string Key)
        {
            string r; ///= -1;
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    string sQuery = "SELECT KEYVALUE FROM GNR.TBLCONFIG WHERE KEYNAME=@KeyName";
                    con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@KeyName", Key);


                    r = con.ExecuteScalar<string>(sQuery, param, commandType: CommandType.Text);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return r;

        }

        public async static Task<string> GetConfigAsync(string Key)
        {
            string r; ///= -1;
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    string sQuery = "SELECT KEYVALUE FROM GNR.TBLCONFIG WHERE KEYNAME=@KeyName";
                    con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@KeyName", Key);


                    r = await con.ExecuteScalarAsync<string>(sQuery, param, commandType: CommandType.Text);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return r;

        }


        public async static Task<int> SetConfigAsync(string Key, string value)
        {
            int r; ///= -1;
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    string sQuery = string.Format(@"UPDATE GNR.TBLCONFIG SET KEYVALUE=@KeyValue WHERE KEYNAME=@KeyName");
                    con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@KeyName", Key);
                    param.Add("@KeyValue", value);

                    r = await con.ExecuteScalarAsync<int>(sQuery, param, commandType: CommandType.Text);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return r;

        }



        public static int StoreValue(string Key, string value)
        {
            int r; ///= -1;
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {
                    string iQuery = "INSERT INTO GNR.TBLSTOREVALUE(KEYNAME , VALUE) VALUES(@KEYNAME , @VALUE)";

                    con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@KEYNAME", Key);
                    param.Add("@VALUE", value);


                    r = con.Execute(iQuery, param, commandType: CommandType.Text);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return r;

        }

        public static StoreValueResult ReadValue(string Key)
        {
            StoreValueResult r = new StoreValueResult(); ///= -1;
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    // string sQuery = "SELECT TOP 1 VALUE , FORMAT(INSERTEDDATETIME,'dd/MM/yyyy hh:mm:ss') AS INSERTEDDATETIME FROM GNR.TBLSTOREVALUE WHERE KEYNAME=@KeyName ORDER BY ID DESC";
                    string sQuery = "SELECT TOP 1 VALUE , INSERTEDDATETIME FROM GNR.TBLSTOREVALUE WHERE KEYNAME=@KeyName ORDER BY ID DESC";
                    con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@KeyName", Key);


                    r = con.Query<StoreValueResult>(sQuery, param, commandType: CommandType.Text).Single();

                }
            }
            catch (Exception ex)
            {
                //throw ex;
            }

            return r;

        }



        #endregion

        #region IO
        public static int SaveFileToDB(DBFile file)
        {
            int r = 0;
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    string sQuery = "[gnr].[InsertDBFile]";
                    con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Name", file.Name);
                    param.Add("@FileType", file.FileType);
                    param.Add("@DataFile", file.DataFile, DbType.Binary);
                    param.Add("@Length", file.Length);
                    param.Add("@Owner", file.Owner);

                    r = (int)con.ExecuteScalar(sQuery, param, commandType: CommandType.StoredProcedure);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return r;
        }

        public static string ToBase64ImageString(this byte[] data)
        {
            if (data != null)
                return string.Format("data:image/jpeg;base64,{0}", Convert.ToBase64String(data));
            else
                return null;
        }

        public static DBFile GetFileFromDB(int FileID, string Mobile)
        {
            DBFile result = new DBFile();
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    string sQuery = "[gnr].[GetDBFile]";
                    con.Open();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@FileID", FileID);
                    param.Add("@Mobile", Mobile);

                    result = con.Query<DBFile>(sQuery, param, commandType: CommandType.StoredProcedure).FirstOrDefault();


                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result;
        }

        #endregion

        #region panel


        public static async Task<PanelInfo> GetPanelInfo(string mobile)
        {
            // Task<PanelInfo> result;
            //  PanelInfo result = new PanelInfo();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[gnr].[getCustData_Saleinfo]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@mobile", mobile);

                    var result = await con.QueryFirstAsync<PanelInfo>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result;

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }


        public static async Task<List<Announcement>> GetAnnouncement(string mobile)
        {
            // Task<PanelInfo> result;
            //  PanelInfo result = new PanelInfo();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[gnr].[getAnnouncement_Hdr]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@mobile", mobile);

                    var result = await con.QueryAsync<Announcement>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }

        public static async Task<AnnouncementItem> GetAnnouncementItem(int ID)
        {
            // Task<PanelInfo> result;
            //  PanelInfo result = new PanelInfo();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[gnr].[getAnnouncement_Itm]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@ID", ID);

                    var result = await con.QueryAsync<AnnouncementItem>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.FirstOrDefault();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }

        public static async Task<List<AddressModel>> GetAddressList(string mobile)
        {
            //gnr.GetCities 
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[pnl].[GetAddress]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);


                    var result = await con.QueryAsync<AddressModel>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public static async Task<ResultMessage> RemoveAddress (string Mobile , int ID )
        {
            int r = 0;
            ResultMessage result = new ResultMessage();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[pnl].[RemoveAddress]";
                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", Mobile);
                    param.Add("@ID", ID);
                  


                    r = await con.ExecuteScalarAsync<int>(sQuery, param, commandType: CommandType.StoredProcedure);

                }


            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                // throw ex;
            }
            finally
            {
                if (r > 0)
                {
                    result.Success = true;
                    result.ResultCode = r;
                    result.Message = "آدرس با موفقیت حذف شد.";
                }
            }


            return result;

        }

        public static async Task<ResultMessage> InsertAddress(string Mobile, AddressModel address)
        {
            int r = 0;
            ResultMessage result = new ResultMessage();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[pnl].[InsertAddress]";
                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", Mobile);
                    param.Add("@Title", address.Title);
                    param.Add("@State", address.State);
                    param.Add("@City", address.City);
                    param.Add("@Region", address.Region);
                    param.Add("@Address", address.Address);
                    param.Add("@PostCode", address.PostCode);
                    param.Add("@Latitude", address.Latitude);
                    param.Add("@Longitude", address.Longitude);
                    param.Add("@ForEdit", address.ForEdit);


                    r = await con.ExecuteScalarAsync<int>(sQuery, param, commandType: CommandType.StoredProcedure);

                }


            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                // throw ex;
            }
            finally
            {
                if (r > 0)
                {
                    result.Success = true;
                    result.ResultCode = r;
                    result.Message = "آدرس با موفقیت ثبت شد.";
                }
            }


            return result;
        }


        public static async Task<List<CityItem>> GetCities()
        {
            //gnr.GetCities 
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "gnr.GetCities";
                    await con.OpenAsync();



                    var result = await con.QueryAsync<CityItem>(sQuery, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }



        public static async Task<List<ContentItem>> GetContent(string Mobile)
        {
            //gnr.GetCities 
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "gnr.GetContent";

                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", Mobile);

                    var result = await con.QueryAsync<ContentItem>(sQuery, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public static async Task<ContentItem> GetContentByKey(string Mobile, string KeyName)
        {
            //gnr.GetCities 
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "gnr.GetContentByKey";

                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Mobile", Mobile);
                    param.Add("@KeyName", KeyName);

                    var result = await con.QueryAsync<ContentItem>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList().FirstOrDefault();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public static async Task<List<CityItem>> GetProvinces()
        {
            //gnr.GetCities 
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "gnr.GetProvinces";
                    await con.OpenAsync();



                    var result = await con.QueryAsync<CityItem>(sQuery,  commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public static async Task<List<SearchResult>> DoSearch(string Mobile, string Term)
        {
            //gnr.GetCities 
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[src].[getSearchData]";

                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Mobile", Mobile);
                    param.Add("@Val", Term);
                    var result = await con.QueryAsync<SearchResult>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public static async Task<string> getSearchResult(string mobile, string typeID, string searchType, string searchResult, string linkParam)
        {

            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[src].[getSearchLink]";

                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@TypeID", typeID);
                    param.Add("@SearchType", searchType);
                    param.Add("@SearchResult", searchResult);
                    param.Add("@LinkParam", linkParam);
                    param.Add("@MobileNo", mobile);

                    var result = await con.QueryAsync<string>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return string.Join("", result);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }



        #endregion

        #region purchaseRecords

        public static async Task<List<PurchaseRecordsOverview>> GetPurchaseRecords(string mobile)
        {
            // Task<PanelInfo> result;
            //  PanelInfo result = new PanelInfo();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[rpt].[getPurchaseRecord]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@mobile", mobile);

                    var result = await con.QueryAsync<PurchaseRecordsOverview>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }

        //await conn.OpenAsync();
        //var result = await conn.QueryMultipleAsync(
        //    "YourStoredProcedureName",
        //    new { param1 = 1, param2 = 2 },
        //    null, null, CommandType.StoredProcedure);

        //// read as IEnumerable<dynamic>
        //var table1 = await result.ReadAsync();
        //var table2 = await result.ReadAsync();

        //// read as typed IEnumerable
        //var table3 = await result.ReadAsync<Table1>();
        //var table4 = await result.ReadAsync<Table2>();

        ////Assert
        //Assert.IsNotEmpty(table1);
        //Assert.IsNotEmpty(table2);
        //Assert.IsNotEmpty(table3);
        //Assert.IsNotEmpty(table4);

        public static async Task<PurchaseDetails> GetPurchaseDetails(string mobile, string orderno, int doctype)
        {
            PurchaseDetails purchase = new PurchaseDetails();
            //  PanelInfo result = new PanelInfo();

            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[rpt].[GetPurchaseDetails]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@mobile", mobile);
                    param.Add("@OrderNo", orderno);
                    param.Add("@ResultType", 0);
                    param.Add("@DocType ", doctype);

                    var result = await con.QueryMultipleAsync(sQuery, param, commandType: CommandType.StoredProcedure);

                    // read as IEnumerable<dynamic>

                    purchase.T1 = await result.ReadFirstAsync<T1>();
                    purchase.T2 = await result.ReadFirstAsync<T2>();
                    purchase.T3 = await result.ReadFirstAsync<T3>();
                    purchase.T4 = await result.ReadFirstAsync<T4>();
                    purchase.Items = await result.ReadAsync<PurchaseItem>();
                    purchase.T6 = await result.ReadFirstAsync<T6>();
                    purchase.T7 = await result.ReadFirstAsync<T7>();

                    return purchase;

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }




        #endregion

        #region purchaseRecordsV2

        public static async Task<List<PurchaseRecordsOverviewV2>> GetPurchaseRecordsV2(string mobile)
        {
            // Task<PanelInfo> result;
            //  PanelInfo result = new PanelInfo();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[rpt].[getPurchaseRecord_v2]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@mobile", mobile);
                    //param.Add("@from", from);
                    //param.Add("@to", to);

                    var result = await con.QueryAsync<PurchaseRecordsOverviewV2>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }


        public static async Task<List<PurchaseRecordsOverviewV2>> GetPurchaseHeader(string mobile)
        {
            // Task<PanelInfo> result;
            //  PanelInfo result = new PanelInfo();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[rpt].[getPurchaseHeader]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@mobile", mobile);
                    //param.Add("@from", from);
                    //param.Add("@to", to);

                    var result = await con.QueryAsync<PurchaseRecordsOverviewV2>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }



        public static async Task<List<PurchaseRecordsOverviewV2>> GetPurchaseRecordsV2(string mobile, string from, string to)
        {
            // Task<PanelInfo> result;
            //  PanelInfo result = new PanelInfo();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[rpt].[getPurchaseRecord_v2]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@mobile", mobile);
                    param.Add("@from", from);
                    param.Add("@to", to);

                    var result = await con.QueryAsync<PurchaseRecordsOverviewV2>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }


        public static async Task<PurchaseDetails> GetPurchaseDetailsV2(string mobile, string orderno, int doctype, int resultType)
        {
            PurchaseDetails purchase = new PurchaseDetails();
            //  PanelInfo result = new PanelInfo();

            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[rpt].[GetPurchaseDetails]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@mobile", mobile);
                    param.Add("@OrderNo", orderno);
                    param.Add("@ResultType", resultType);
                    param.Add("@DocType ", doctype);

                    var result = await con.QueryMultipleAsync(sQuery, param, commandType: CommandType.StoredProcedure);

                    // read as IEnumerable<dynamic>
                    if (resultType == 0)
                    {
                        purchase.T1 = await result.ReadFirstAsync<T1>();
                        purchase.T2 = await result.ReadFirstAsync<T2>();
                        purchase.T3 = await result.ReadFirstAsync<T3>();
                        purchase.T4 = await result.ReadFirstAsync<T4>();
                        purchase.Items = await result.ReadAsync<PurchaseItem>();
                        purchase.T6 = await result.ReadFirstAsync<T6>();
                        purchase.T7 = await result.ReadFirstAsync<T7>();
                    }
                    else
                    {
                        purchase.Items = await result.ReadAsync<PurchaseItem>();
                    }

                    return purchase;

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }

        //public static async Task<List<PurchaseItem>> GetFullPurchaseDetailsRecords(string mobile, int doctype)
        //{


        //    try
        //    {
        //        using (var con = new SqlConnection(connString))
        //        {

        //            string sQuery = "[rpt].[GetPurchaseDetailsFull]";
        //            await con.OpenAsync();

        //            DynamicParameters param = new DynamicParameters();
        //            param.Add("@mobile", mobile);
        //            param.Add("@ResultType", 5);
        //            param.Add("@DocType ", doctype);

        //            var result = await con.QueryAsync<PurchaseItem>(sQuery, param, commandType: CommandType.StoredProcedure);


        //            return  result.ToList();



        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }

        //    //return new Task<PanelInfo>();
        //}

        public static async Task<string> GetSearchViewLink(string mobile, string searchVal)
        {


            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[src].[getSearchViewLink]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);
                    param.Add("@SearchVal", searchVal);
               


                    //var result = await con.QueryAsync<FullPurchaseRecord>(sQuery, param, commandType: CommandType.StoredProcedure);
                    var result = await con.QueryAsync<string>(sQuery, param, commandType: CommandType.StoredProcedure);


                    return string.Join("", result);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }



        public static async Task<string> GetFullPurchase(string mobile)
        {


            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[rpt].[getJSONPurchaseRecord]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@mobile", mobile);


                    //var result = await con.QueryAsync<FullPurchaseRecord>(sQuery, param, commandType: CommandType.StoredProcedure);
                    var result = await con.QueryAsync<string>(sQuery, param, commandType: CommandType.StoredProcedure);


                    return string.Join("", result);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }



        public static async Task<string> GetPurchaseByRange(string mobile, int state, int from, int fetchCount, bool statOnly)
        {


            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[rpt].[getOrderInfoDetails]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Mobile", mobile);
                    param.Add("@State", state);
                    param.Add("@From", from);
                    param.Add("@FetchCount", fetchCount);
                    if (statOnly) param.Add("@All", 1);
                    //var result = await con.QueryAsync<FullPurchaseRecord>(sQuery, param, commandType: CommandType.StoredProcedure);
                    var result = await con.QueryAsync<string>(sQuery, param, commandType: CommandType.StoredProcedure);


                    return string.Join("", result);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }


        public static async Task<string> GetPurchaseByID(string mobile,int orderNo, int state)
        {


            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[rpt].[getOrderInfoDetails]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Mobile", mobile);
                    param.Add("@State", state);
                    param.Add("@OrderNo", orderNo);
                 

                    var result = await con.QueryAsync<string>(sQuery, param, commandType: CommandType.StoredProcedure);


                    return string.Join("", result);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }

        public static async Task<List<OrderStat>> GetPurchaseStat(string mobile)
        {


            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[rpt].[getOrderInfoDetails]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Mobile", mobile);

                    param.Add("@All", 1);
                    //var result = await con.QueryAsync<FullPurchaseRecord>(sQuery, param, commandType: CommandType.StoredProcedure);
                    var result = await con.QueryAsync<OrderStat>(sQuery, param, commandType: CommandType.StoredProcedure);


                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }



        #endregion

        #region credit


        public static async Task<int> HasCreditPayment(string mobile)
        {
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[ipg].[HasCreditPayment]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@mobile", mobile);

                    var result = await con.ExecuteScalarAsync<int>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result;

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static async Task<IPG> GetIPG(string mobile)
        {
            // Task<PanelInfo> result;
            //  PanelInfo result = new PanelInfo();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[ipg].[GetIpg]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@mobile", mobile);

                    var result = await con.QueryAsync<IPG>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.Single<IPG>();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }


        public static async Task<int> SaveIPGResult(PaymentCallback payment)
        {
            // Task<PanelInfo> result;
            //  PanelInfo result = new PanelInfo();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[ipg].[InsertIpgInfo]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MID", payment.MID);
                    param.Add("@ResNum", payment.ResNum);
                    param.Add("@RefNum", payment.RefNum);
                    param.Add("@TraceNo", payment.TraceNo);
                    param.Add("@CustomerRefNum", payment.CustomerRefNum);
                    param.Add("@RedirectUrl", payment.redirectURL);
                    param.Add("@State", payment.State);
                    param.Add("@CardHashPan", payment.CardHashPan);
                    param.Add("@CardMaskPan", payment.CardMaskPan);
                    param.Add("@TransactionAmount", payment.transactionAmount);
                    param.Add("@EmailAddress", payment.emailAddress);
                    param.Add("@MobileNo", payment.mobileNo);
                    param.Add("@Token", payment.Token);
                    var result = await con.ExecuteScalarAsync(sQuery, param, commandType: CommandType.StoredProcedure);
                    return (int)result;

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }


        public static async Task<int> SaveIPGVerifyResult(string ResNum, string RefNum, string CustomerRefNum, string StatusDescription, string Response, int IsVerified)
        {
            // Task<PanelInfo> result;
            //  PanelInfo result = new PanelInfo();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[ipg].[InsertIpgVerified]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();

                    param.Add("@ResNum", ResNum);
                    param.Add("@RefNum", RefNum);
                    param.Add("@CustomerRefNum", CustomerRefNum);
                    param.Add("@StatusDescription", StatusDescription);
                    param.Add("@Response", Response);
                    param.Add("@IsVerified", IsVerified);
                    var result = await con.ExecuteScalarAsync(sQuery, param, commandType: CommandType.StoredProcedure);
                    return (int)result;

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }


        public static async Task<int> InsertICStart(string NationalCode, string Mobile, string Data)
        {
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[ipg].[InsertICStart]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@mobile", Mobile);
                    param.Add("@NationalCode", NationalCode);
                    param.Add("@Data", Data);

                    var result = await con.ExecuteScalarAsync<int>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result;

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static string GetICStart(string NationalCode, string Mobile)
        {
            // Task<PanelInfo> result;
            //  PanelInfo result = new PanelInfo();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[ipg].[getIcStart]";
                    //  await con.OpenAsync();
                    con.Open();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Mobile", Mobile);
                    param.Add("@NationalCode", NationalCode);

                    // var result = await con.QueryAsync<string>(sQuery, param, commandType: CommandType.StoredProcedure);
                    var result = con.Query<string>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.Single<string>();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public static int InsertCreditStatus(string JSONData, string PDFUrl, string NationalCode, string Mobile, string ResNum)
        {
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[ipg].[InsertCreditStatus]";
                    //  await con.OpenAsync();
                    con.Open();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Mobile", Mobile);
                    param.Add("@NationalCode", NationalCode);
                    param.Add("@ResNum", ResNum);
                    param.Add("@JSONData", JSONData);
                    param.Add("@PDFUrl", PDFUrl);

                    // var result = await con.QueryAsync<string>(sQuery, param, commandType: CommandType.StoredProcedure);
                    var result = con.ExecuteScalar<int>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result;

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public static async Task<CreditStatus> GetCreditStatus(string mobile)
        {

            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[ipg].[GetCreditStatus]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@mobile", mobile);

                    var result = await con.QueryAsync<CreditStatus>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.Single<CreditStatus>();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }
        #endregion

        #region irankish
        public static async Task<int> SaveResponse(string mobile, string response)
        {

            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[prm].[saveResponse]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Mobile", mobile);
                    param.Add("@Response", response);

                    var result = await con.QueryAsync(sQuery, param, commandType: CommandType.StoredProcedure);

                    return 1;
                }
            }
            catch (Exception ex)
            {
                throw ex;
                return 0;
            }



            //return new Task<PanelInfo>();
        }

        public static async Task<int> SaveIdentityResult(string mobile, IdentityResult identityResult)
        {

            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "prm.SaveIdentityResult";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Mobile", mobile);
                    param.Add("@fName", identityResult.fName);
                    param.Add("@lName", identityResult.lName);
                    param.Add("@birthDate", identityResult.birthDate);
                    param.Add("@fatherName", identityResult.fatherName);
                    param.Add("@firstNameLatin", identityResult.firstNameLatin);
                    param.Add("@lastNameLatin", identityResult.lastNameLatin);
                    param.Add("@nationalCode", identityResult.nationalCode);
                    param.Add("@realMobile", identityResult.mobile);




                    var result = await con.QueryAsync(sQuery, param, commandType: CommandType.StoredProcedure);

                    return 1;
                }
            }
            catch (Exception ex)
            {
                throw ex;
                return 0;
            }



            //return new Task<PanelInfo>();
        }

        public static async Task<int> saveBankCard(string mobile, string accountNumber, string cardHash)
        {

            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "bnk.[SaveBankCard]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Mobile", mobile);
                    param.Add("@AccountNumber", accountNumber);
                    param.Add("@CardHash", cardHash);
                   


                    int result = await con.ExecuteScalarAsync<int>(sQuery, param, commandType: CommandType.StoredProcedure);

                    return result;
                }
            }
            catch (Exception ex)
            {
                throw ex;

            }



            //return new Task<PanelInfo>();
        }


        
        public static async Task<int> SaveRequestCredit(string mobile, int step , bool isSuccess, string responseString)
        {

            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "bnk.[InsertRequestCredit]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Mobile", mobile);
                    param.Add("@Step", step);
                    param.Add("@IsSuccess", isSuccess);
                    param.Add("@ResponseString", responseString);
                  

                    int result = await con.ExecuteScalarAsync<int>(sQuery, param, commandType: CommandType.StoredProcedure);

                    return result;
                }
            }
            catch (Exception ex)
            {
                throw ex;
                
            }



            //return new Task<PanelInfo>();
        }


        public static async Task<CreditRequestResult> GetRequestCredit(string mobile)
        {

            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "bnk.GetRequestCredit";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Mobile", mobile);


                   var result = await con.QueryAsync<CreditRequestResult>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.SingleOrDefault<CreditRequestResult>();
                   
                }
            }
            catch (Exception ex)
            {
                throw ex;
                
            }



            //return new Task<PanelInfo>();
        }


        #endregion

        #region MY-Accounting

        public static async Task<MyAccounting> GetMyAccountingInfo(string mobile)
        {


            List<MonthlySaleData> lstSaleData = await DataIntract.GetCustSaleDataMonthly(mobile);

            List<Cheque> lstCheque = await DataIntract.GetChequeList(mobile);

            List<ChequeStatus> lstChequeStatus = await DataIntract.GetChequeStatusList(mobile);

            List<OpenInvoice> lstOpenInvoice = await DataIntract.GetOpenInvoiceList(mobile);
            PurchaseProfit lstPurchaseProfit = await DataIntract.GetPurchaseProfit(mobile);

            Credit credit = await DataIntract.GetCredit(mobile);

            List <ChequeStatusType> lstChequeTypes= await DataIntract.GetChequeStatusTypes();
            

            MyAccounting myAccount = new MyAccounting();

            myAccount.MonthlySaleData = lstSaleData;
            myAccount.ChequeStatusData = lstChequeStatus;
            myAccount.ChequeData = lstCheque;
            myAccount.OpenInvoiceData = lstOpenInvoice;
            myAccount.Credit = credit;

            myAccount.Profit = lstPurchaseProfit;
            myAccount.ChequeTypeList = lstChequeTypes;
            return myAccount;
        }



        public static async Task<List<MonthlySaleData>> GetCustSaleDataMonthly(string mobile)
        {

            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[gnr].[getCustSaleDataMonthly]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);

                    var result = await con.QueryAsync<MonthlySaleData>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }


        public static async Task<List<ChequeStatus>> GetChequeStatusList(string mobile)
        {

            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[fin].[GetChequeStatus]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);

                    var result = await con.QueryAsync<ChequeStatus>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }


        public static async Task<List<Cheque>> GetChequeList(string mobile)
        {

            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[fin].[GetChequeList]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);

                    var result = await con.QueryAsync<Cheque>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }

        public static async Task<List<OpenInvoice>> GetOpenInvoiceList(string mobile)
        {

            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[fin].[GetCustomerOpenInvoiceList]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);

                    var result = await con.QueryAsync<OpenInvoice>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }

        public static async Task<PurchaseProfit> GetPurchaseProfit(string mobile)
        {

            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[fin].[GetPurchaseProfit]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);

                    var result = await con.QueryAsync<PurchaseProfit>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList().FirstOrDefault<PurchaseProfit>();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }

        
        public static async Task<Credit> GetCredit(string mobile)
        {

            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[fin].[GetCustCredit]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);

                    var result = await con.QueryFirstAsync<Credit>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result;

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }



        public static async Task<List<ChequeStatusType>> GetChequeStatusTypes()
        {

            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[fin].[GetChequeStatusList]";
                    await con.OpenAsync();

                    //DynamicParameters param = new DynamicParameters();
                    //param.Add("@MobileNo", mobile);

                    var result = await con.QueryAsync<ChequeStatusType>(sQuery, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }


        //[fin].[GetCustomerOpenInvoiceList]



        //[fin].[GetChequeList] 

        #endregion

        #region ticket

        public static async Task<List<Ticket>> GetTicketList(string mobile)
        {
            // Task<PanelInfo> result;
            //  PanelInfo result = new PanelInfo();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[tck].[GetTicketList]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@mobile", mobile);

                    var result = await con.QueryAsync<Ticket>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }


        public static async Task<List<Department>> GetDepartmentList()
        {
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[tck].[GetDepartmentInfo]";
                    await con.OpenAsync();

                    var result = await con.QueryAsync<Department>(sQuery, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public static async Task<List<Priority>> GetPriorityList()
        {
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "tck.GetPriority";
                    await con.OpenAsync();

                    var result = await con.QueryAsync<Priority>(sQuery, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public static async Task<ResultMessage> InsertTicket(string Mobile, string Title, int DeptID, int PriorityID, string Issue, int FireRef)
        {
            int r = 0;
            ResultMessage result = new ResultMessage();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[tck].[InsertTicket]";
                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", Mobile);
                    param.Add("@Title", Title);
                    param.Add("@DepertmentID", DeptID);
                    param.Add("@PriorityID", PriorityID);
                    param.Add("@Issue", Issue);
                    param.Add("@FileRef", FireRef);
                    r = await con.ExecuteScalarAsync<int>(sQuery, param, commandType: CommandType.StoredProcedure);

                }


            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                // throw ex;
            }
            finally
            {
                if (r > 0)
                {
                    result.Success = true;
                    result.ResultCode = r;
                    result.Message = "تیکت با موفقیت ارسال شد.";
                }
            }


            return result;
        }

        public static async Task<List<TicketMessage>> GetTicketMessageList(string Mobile, int TicketRef)
        {
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[tck].[GetTicketMessage]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", Mobile);
                    param.Add("@TicketID", TicketRef);

                    var result = await con.QueryAsync<TicketMessage>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public static async Task<ResultMessage> InsertNewTicketMessage(string Mobile, int TicketRef, int FileRef, string Message, int ReplyRef)
        {
            int r = 0;
            ResultMessage result = new ResultMessage();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[tck].[InsertTblMessage]";
                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", Mobile);
                    param.Add("@TicketID", TicketRef);
                    param.Add("@Message", Message);
                    param.Add("@FileRef", FileRef);
                    param.Add("@ReplyRef", ReplyRef);
                    param.Add("@IsCustomer", 1);
                    r = await con.ExecuteScalarAsync<int>(sQuery, param, commandType: CommandType.StoredProcedure);

                }


            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                // throw ex;
            }
            finally
            {
                if (r > 0)
                {
                    result.Success = true;
                    result.ResultCode = r;
                    result.Message = "پیام با موفقیت ارسال شد.";
                }
            }


            return result;
        }

        public static async Task<ResultMessage> DeleteTicketMessage(string Mobile, int MessageRef)
        {
            int r = 0;
            ResultMessage result = new ResultMessage();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[tck].[DelTicketMassage]";
                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", Mobile);
                    param.Add("@MessageId", MessageRef);

                    r = await con.ExecuteScalarAsync<int>(sQuery, param, commandType: CommandType.StoredProcedure);

                }


            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                // throw ex;
            }
            finally
            {
                if (r > 0)
                {
                    result.Success = true;
                    result.ResultCode = r;
                    result.Message = "پیام با موفقیت حذف شد.";
                }
            }


            return result;
        }

        public static async Task<ResultMessage> IsValidMessageAttachRef(string Mobile, int MessageRef, int FileRef)
        {
            int r = 0;
            ResultMessage result = new ResultMessage();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[tck].[IsValidMessageAttachRef]";
                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", Mobile);
                    param.Add("@MessageRef", MessageRef);
                    param.Add("@ResRef", FileRef);
                    r = await con.ExecuteScalarAsync<int>(sQuery, param, commandType: CommandType.StoredProcedure);

                }


            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                // throw ex;
            }
            finally
            {
                if (r > 0)
                {
                    result.Success = true;
                    result.ResultCode = r;
                    result.Message = "معتبر است";
                }
            }


            return result;
        }


        public static async Task<ResultMessage> CloseTicket(string Mobile, int TicketRef)
        {
            int r = 0;
            ResultMessage result = new ResultMessage();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[tck].[CloseTicket]";
                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", Mobile);
                    param.Add("@TicketID", TicketRef);

                    r = await con.ExecuteScalarAsync<int>(sQuery, param, commandType: CommandType.StoredProcedure);

                }


            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                // throw ex;
            }
            finally
            {
                if (r > 0)
                {
                    result.Success = true;
                    result.ResultCode = r;
                    result.Message = "تیکت با موفقیت بسته شد.";
                }
            }


            return result;
        }


        #endregion

        #region support

        public static async Task<List<SupportCatList>> GetCustomerVisitor(string mobile)
        {
            // Task<PanelInfo> result;
            //  PanelInfo result = new PanelInfo();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[sup].[GetSupportCatList]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);

                    var result = await con.QueryAsync<SupportCatList>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }

        public static async Task<List<CustomerVisitorInfo>> GetRelatedVisitor(string mobile)
        {
            // Task<PanelInfo> result;
            //  PanelInfo result = new PanelInfo();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[gnr].[GetCustomerPartners]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);

                    var result = await con.QueryAsync<CustomerVisitorInfo>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }


        public static async Task<List<BasketCat>> GetBasketMaterial(string mobile,string basketRef)
        {
            // Task<PanelInfo> result;
            //  PanelInfo result = new PanelInfo();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[gnr].[GetBasketMaterial]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);
                    param.Add("@Basket", basketRef);

                    var result = await con.QueryAsync<BasketCat>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }

        public static async Task<List<SupportCatList>> GetSupportCatList(string mobile)
        {
            // Task<PanelInfo> result;
            //  PanelInfo result = new PanelInfo();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[sup].[GetSupportCatList]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);
                     
                    var result = await con.QueryAsync<SupportCatList>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }


        public static async Task<List<SupportTicket>> GetSupportTicketList(string mobile)
        {
            // Task<PanelInfo> result;
            //  PanelInfo result = new PanelInfo();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[sup].[GetSupport]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);

                    var result = await con.QueryAsync<SupportTicket>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }


        public static async Task<ResultMessage> InsertSupportTicket(string Mobile, string Memo, int CatRef, int DocRef)
        {
            int r = 0;
            ResultMessage result = new ResultMessage();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[sup].[InsertSupportTicket]";
                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", Mobile);
                    param.Add("@Memo", Memo);
                    param.Add("@CatRef", CatRef);
                    param.Add("@DocRef", DocRef);
                
                    r = await con.ExecuteScalarAsync<int>(sQuery, param, commandType: CommandType.StoredProcedure);

                }


            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                // throw ex;
            }
            finally
            {
                if (r > 0)
                {
                    result.Success = true;
                    result.ResultCode = r;
                    result.Message = "درخواست شما با موفقیت ثبت شد";
                    result.Data = string.Format("شماره پیگیری : {0}", r.ToString());
                }
            }


            return result;
        }


        #endregion

        #region survey

        public static async Task<List<Survey>> GetSurveyList(string mobile)
        {
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[sur].[getSurvey]";
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);
                    await con.OpenAsync();

                    var result = await con.QueryAsync<Survey>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public static async Task<List<SurveyQuestion>> GetSurveyQuestionList(int SurveyRef)
        {
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[sur].[getQuestionHdr]";
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Sref", SurveyRef);

                    await con.OpenAsync();

                    var result = await con.QueryAsync<SurveyQuestion>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public static async Task<List<SurveyQuestionItem>> GetSurveyQuestionItemList(int hdrRef)
        {
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[sur].[getQuestionItm]";
                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@hdrRef", hdrRef);
                    var result = await con.QueryAsync<SurveyQuestionItem>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public static async Task<List<SurveyQuestionItem>> GetAllSurveyQuestionItemList(int surveyRef)
        {
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[sur].[getAllQuestionItem]";
                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@surveyRef", surveyRef);
                    var result = await con.QueryAsync<SurveyQuestionItem>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public static async Task<List<MyFav>> GetMyFavList(string Mobile)
        {
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "mms.GetMyFavourite";
                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Mobile", Mobile);
                    var result = await con.QueryAsync<MyFav>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public static async Task<List<OrderSurvey>> GetOrderSurvey(string Mobile)
        {
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[sur].[GetOrderSurvey]";
                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Mobile", Mobile);

                    var result = await con.QueryAsync<OrderSurvey>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                 
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }



        public static async Task<ResultMessage> InsertSurveyResult(string Mobile, string DataJson)
        {
            int r = 0;
            ResultMessage result = new ResultMessage();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[sur].[InsertAnswers]";
                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", Mobile);
                    param.Add("@DataJson", DataJson);

                    r = await con.ExecuteScalarAsync<int>(sQuery, param, commandType: CommandType.StoredProcedure);

                }


            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                // throw ex;
            }
            finally
            {
                if (r > 0)
                {
                    result.Success = true;
                    result.ResultCode = r;
                    result.Message = "نظرسنجی با موفقیت ارسال شد.";
                }
                else
                {
                    result.Success = false;
                    result.ResultCode = r;
                    result.Message = "خطا در ثبت نظرسنجی.";
                }
            }


            return result;
        }
        #endregion

        #region OrderSurvey
        public static async Task<OrderSurveyResult> InsertOrderSurveyResult(string Mobile, string DataJson)
        {

            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[sur].[InserttblOrderSurveyResult]";
                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Mobile", Mobile);
                    param.Add("@ResultJson", DataJson);

                    var result= await con.QueryAsync<OrderSurveyResult>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList().FirstOrDefault();

                }


            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        #endregion

        #region FAV
        public static async Task<ResultMessage> SetFav(string Mobile, string Material, bool IsRemoved)
        {
            int r = 0;
            ResultMessage result = new ResultMessage();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[mms].[InsertFavouriteMaterials]";
                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();

                    param.Add("@Mobile", Mobile);
                    param.Add("@MaterialNo", Material);
                    param.Add("@IsRemoved", IsRemoved);


                    r = await con.ExecuteScalarAsync<int>(sQuery, param, commandType: CommandType.StoredProcedure);
                  

                }


            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                // throw ex;
            }
            finally
            {
                if (r > 0)
                {
                    result.Success = true;
                    result.ResultCode = IsRemoved ? 1 : 2;
                    result.Message = IsRemoved ?"نشان گذاری لغو شد":"نشان گذاری شد.";
                }
                else
                {
                    result.Success = false;
                    result.ResultCode = r;
                    result.Message = IsRemoved ? "خطا در لغو نشان گذاری کالا." : "خطا در ثبت نشان گذاری کالا.";
                }
            }


            return result;
        }
        #endregion

        #region FAQ

        public static async Task<List<FaqCat>> GetFAQCat(string mobile)
        {
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[faq].[GetFAQCat]";
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);
                    await con.OpenAsync();

                    var result = await con.QueryAsync<FaqCat>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public static async Task<List<Faq>> GetFAQ(string mobile, int CatRef)
        {
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[faq].[GetFAQ]";
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);
                    param.Add("@CatRef", CatRef);
                    await con.OpenAsync();

                    var result = await con.QueryAsync<Faq>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public static async Task<ResultMessage> InsertFAQStat(string Mobile, int FaqRef, int Response)
        {
            int r = 0;
            ResultMessage result = new ResultMessage();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[faq].[InsertFAQStat]";
                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", Mobile);
                    param.Add("@FAQRef", FaqRef);
                    param.Add("@Response", Response);

                    r = await con.ExecuteScalarAsync<int>(sQuery, param, commandType: CommandType.StoredProcedure);

                }


            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                // throw ex;
            }
            finally
            {
                if (r > 0)
                {
                    result.Success = true;
                    result.ResultCode = r;
                    result.Message = "نظر شما با موفقیت ثبت شد.";
                }
            }


            return result;
        }

        #endregion

        #region Score
        public static async Task<List<Score>> GetScoreList(string mobile)
        {
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[scr].[GetScoreList]";
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);
                    await con.OpenAsync();

                    var result = await con.QueryAsync<Score>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public static async Task<List<Coupon>> GetCouponList(string mobile)
        {
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[scr].[GetCustGiftList]";
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);
                    await con.OpenAsync();

                    var result = await con.QueryAsync<Coupon>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public static async Task<Coupon> GetCoupon(string mobile, int giftRef)
        {
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[scr].[GetCustGiftList]";
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);
                    param.Add("@GiftID", giftRef);
                    await con.OpenAsync();

                    var result = await con.QueryAsync<Coupon>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.FirstOrDefault<Coupon>();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public static async Task<GiftDetails> GetGiftDetails(string mobile, int giftRef)
        {
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[scr].[GetGiftDetails]";
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);
                    param.Add("@GiftRef", giftRef);
                    await con.OpenAsync();

                    var result = await con.QueryAsync<GiftDetails>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList().FirstOrDefault<GiftDetails>();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public static async Task<ResultMessage> SetCustGift(string mobile, int giftRef)
        {
            int r = 0;
            ResultMessage result = new ResultMessage();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[scr].[InsertCustGift]";
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);
                    param.Add("@GiftRef", giftRef);
                    await con.OpenAsync();

                    r = await con.ExecuteScalarAsync<int>(sQuery, param, commandType: CommandType.StoredProcedure);



                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                result.ResultCode = r;
                // throw ex;
            }
            finally
            {
                if (r > 0)
                {
                    result.Success = true;
                    result.ResultCode = r;
                    result.Message = "کوپن صادر شد.";
                }

            }


            return result;

        }


        public static async Task<List<ScoreRule>> GetScoreRules(string mobile)
        {
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[scr].[GetScoreRules]";
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);
                    await con.OpenAsync();

                    var result = await con.QueryAsync<ScoreRule>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        #endregion

        #region Message


        public static async Task<string> GetAdminToken()
        {
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "msg.GetLatestAdminToken";
                    await con.OpenAsync();

                    var result = await con.ExecuteScalarAsync<string>(sQuery, commandType: CommandType.StoredProcedure);
                    return result;

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //        @MobileNo nvarchar(11),
        //@Title NVARCHAR(500),
        //@Body Nvarchar(4000)

        public static async Task<ResultMessage> InsertHubClientMessage(string Mobile, string Title, string Body)
        {
            int r = 0;
            ResultMessage result = new ResultMessage();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[MSG].[InsertClientMessage]";
                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", Mobile);
                    param.Add("@Title", Title);
                    param.Add("@Body", Body);

                    r = await con.ExecuteScalarAsync<int>(sQuery, param, commandType: CommandType.StoredProcedure);

                }


            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                // throw ex;
            }
            finally
            {
                if (r > 0)
                {
                    result.Success = true;
                    result.ResultCode = r;
                    result.Message = "پیام با موفقیت ارسال شد.";
                }
            }


            return result;
        }


        #endregion

        #region Notification
        public static async Task<List<Notification>> GetNotificationList(string mobile, int TopCount)
        {
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "msg.GetNotificationList";
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);
                    param.Add("@TopCount", TopCount);
                    await con.OpenAsync();

                    var result = await con.QueryAsync<Notification>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public static async Task<int> GetNotificationCount(string mobile, int Type, bool Unread)
        {
            int r = 0;
            ResultMessage result = new ResultMessage();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "msg.GetNotificationCount";
                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);
                    param.Add("@Type", Type);
                    param.Add("@Unread", Unread);

                    r = await con.ExecuteScalarAsync<int>(sQuery, param, commandType: CommandType.StoredProcedure);

                }

                return r;


            }
            catch (Exception ex)
            {
                throw ex;
            }



        }

        public static async Task<ResultMessage> InsertNotification(AdminNotification notification)
        {
            int r = 0;
            ResultMessage result = new ResultMessage();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "msg.InsertNotification";
                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", notification.Mobile);
                    param.Add("@Title", notification.Title);
                    param.Add("@Message", notification.Message);
                    param.Add("@Type", notification.Type);

                    r = await con.ExecuteScalarAsync<int>(sQuery, param, commandType: CommandType.StoredProcedure);

                }


            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                // throw ex;
            }
            finally
            {
                if (r > 0)
                {
                    result.Success = true;
                    result.ResultCode = r;
                    result.Message = "پیام با موفقیت ثبت شد.";
                }
            }


            return result;
        }



        public static async Task<bool> SetReadFladNotification(string mobile, int NotificationRef)
        {
            int r = 0;
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "msg.SetNotificationUnreadFlag";
                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);
                    param.Add("@NotificationRef", NotificationRef);


                    r = await con.ExecuteAsync(sQuery, param, commandType: CommandType.StoredProcedure);


                }

                return r > 0;
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }

        #endregion

        #region Catalog

        public static async Task<List<Brand>> GetDivisionList(string mobile)
        {
            // Task<PanelInfo> result;brandMat(brandTag:"SUNI", subBrandRef:1, from:0, to : 99 ){id, title, material , materialDescription, qty, price , isFavourit,ph1Title,ph2Title,netweight,consumerPrice,unit,unitQty}
            //  PanelInfo result = new PanelInfo();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[gnr].[GetDivision]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@mobile", mobile);
                  
                    //param.Add("@filter", filter);
                    var result = await con.QueryAsync<Brand>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }
        public static async Task<List<Brand>> GetBrandList(string mobile, string divisionID=null)
        {
            // Task<PanelInfo> result;
            //  PanelInfo result = new PanelInfo();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[gnr].[GetBrand]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@mobile", mobile);
                    param.Add("@DivisionID", divisionID);
                    //param.Add("@filter", filter);
                    var result = await con.QueryAsync<Brand>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }
        public static async Task<List<SubBrand>> GetSubBrandList(string mobile)
        {

            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[gnr].[GetSubBrand]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                  
                    param.Add("@From", 0);

                    param.Add("@To", 99999999);

                    var result = await con.QueryAsync<SubBrand>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }

        public static async Task<List<BrandMatGroup>> GetSubBrand(string mobile, string brand, int subBrandID, int from, int to, string catID = "-1", int matID = -1, string SortTag = null)
        {

            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[gnr].[GetSubBrand]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Mobile", mobile);
                    param.Add("@Brand", brand);
                    param.Add("@SubBrandID", subBrandID);
                    if (catID != "-1") param.Add("@CatID", catID);
                    //if (divisionID != null) param.Add("@DivisionID", divisionID);
                    if (matID > 0) param.Add("@MaterialID", matID);
                    param.Add("@SortTag", SortTag);
                    param.Add("@From", from);

                    param.Add("@To", to);

                    var result = await con.QueryAsync<BrandMatGroup>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }

        public static async Task<List<SubDivision>> GetAllDivision(string mobile)
        {

            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[gnr].[GetAllDivision]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Mobile", mobile);

                    var result = await con.QueryAsync<SubDivision>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }

        public static async Task<List<BrandMatGroup>> GetSubDivision(string mobile,int mainGroupID=-1, int from=-1, int to=-1, int matID = -1)
        {

            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[gnr].[GetDivisionMaterial]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Mobile", mobile);
                    //param.Add("@DivisionID", divitionID);
                    //param.Add("@BrandID", brandID);
                    if (mainGroupID != -1) param.Add("@MainGroupID", mainGroupID);
                    if (matID > 0) param.Add("@MaterialID", matID);
                    param.Add("@From", from);
                    param.Add("@To", to);

                    var result = await con.QueryAsync<BrandMatGroup>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }


        #endregion

        #region FirebaseNotify

        public static async Task<ResultMessage> SetFirebaseToken(string Mobile, string Token)
        {
            int r = 0;
            ResultMessage result = new ResultMessage();
            try
            {
                using (IDbConnection con = new SqlConnection(connString))
                {

                    string sQuery = "[MSG].[SetFCGToken]";
                    con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@mobile", Mobile);
                    param.Add("@token", Token);
                    r = await con.ExecuteScalarAsync<int>(sQuery, param, commandType: CommandType.StoredProcedure);

                }


            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                // throw ex;
            }
            finally
            {
                if (r > 0) result.Success = true;
            }


            return result;
        }

        #endregion

        #region Audit

        public static async Task<bool> IsValidAgentCode(string mobile,  int? agent)
        {
            int r = 0;
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "pnl.IsAgentCodeValid";
                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);
                    param.Add("@Agent", agent);
            
                    r = await con.ExecuteAsync(sQuery, param, commandType: CommandType.StoredProcedure);


                }

                return r > 0;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static async Task<int> SetActivation(string mobile, int status , string birthDay,
            string firstName , string lastName,string fatherName, bool isAlive , string nationalCode , int? agent)
        {
            int r = 0;
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "prm.SetActivation";
                    await con.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);
                    param.Add("@BirthDay", birthDay);
                    param.Add("@FirstName", firstName);
                    param.Add("@LastName", lastName);
                    param.Add("@FatherName", fatherName);
                    param.Add("@IsAlive", isAlive);
                    param.Add("@ConfirmedMobile", mobile);
                    param.Add("@NationalCode", nationalCode);
                    //param.Add("@OperatorComment", state);
                    param.Add("@Status", status);
                    param.Add("@Agent", agent);


                    r = (int)await con.ExecuteScalarAsync(sQuery, param, commandType: CommandType.StoredProcedure);


                }

                return r;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static async Task<List<AuditState>> GetAuditState(string mobile)
        {
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[prm].[GetAuditStatus]";
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);
                    await con.OpenAsync();

                    var result = await con.QueryAsync<AuditState>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        #endregion

        #region Promotion
        public static async Task<List<PromoCat>> GetPromoCatList(string mobile)
        {
   
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[dis].[getCustomerActiveDiscount]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);
                    param.Add("@step", 0);
                    var result = await con.QueryAsync<PromoCat>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }


        public static async Task<List<PromoSubCat>> GetPromoSubCatList(string mobile, string SPART)
        {
            // Task<PanelInfo> result;
            //  PanelInfo result = new PanelInfo();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[dis].[getCustomerActiveDiscount]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);
                    param.Add("@step", 1);
                    param.Add("@Division", SPART);
                    
                    var result = await con.QueryAsync<PromoSubCat>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToList();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }


        public static async Task<List<Promo>> GetPromo(string mobile, string SPART, string PH2)
        {
            // Task<PanelInfo> result;
            //  PanelInfo result = new PanelInfo();
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[dis].[getCustomerActiveDiscount]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);
                    param.Add("@step", 2);
                    param.Add("@Division", SPART);
                    param.Add("@PH2", PH2);

                    var result = await con.QueryAsync<PromoRaw>(sQuery, param, commandType: CommandType.StoredProcedure);

                    List<PromoRaw> promoRaws=result.ToList();

                    var output = promoRaws.GroupBy(p => new { p.HdrCaptionRef, p.HdrCaption })
                    .Select(g => new Promo
                    {
                        HdrCaptionRef = g.Key.HdrCaptionRef,
                        HdrCaption = g.Key.HdrCaption,
                        Items = g.Select(l => new PromoItem
                        {
                            VKORG = l.VKORG,
                            PRHDA = l.PRHDA,
                            MaterialGroup = l.MaterialGroup,
                            Dis_Condition = l.Dis_Condition,
                            Dis_Rule = l.Dis_Rule,
                            PrizeName = l.PrizeName,
                            R1 = l.R1,
                            PrizeCode=l.PrizeCode,
                            IsPrizeBOM=l.IsPrizeBOM
                        }).OrderBy(x => x.R1).ToList<PromoItem>()
                    });

                    return output.ToList<Promo>();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

          
        }

        public static async Task<PromoMat> getCombinedPromoMat(string mobile , PromoMatRequest promoMatRequest)
        {

            PromoMat pmat = new PromoMat();

            List<string> mats = await GetPromoMat(mobile, promoMatRequest.VKORG, promoMatRequest.PRHDA, promoMatRequest.MaterialGroup);
            List<string> bomMats = await GetPromoBomMat(mobile, promoMatRequest.VKORG, promoMatRequest.BomPrizeCode);

            pmat.MaterialDescription = mats;
            pmat.MaterialBOMDescription = bomMats;

            return pmat;

        }

        private static async Task<List<string>> GetPromoMat(string mobile, string vkorg=null, string prdha=null, string materialGroup=null)
        {
       
            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[dis].[getDiscountMaterialInfo]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);
                    param.Add("@VKORG", vkorg);
                    param.Add("@PRDHA", prdha);
                    param.Add("@MaterialGroup", materialGroup);

                    var result = await con.QueryAsync<string>(sQuery, param, commandType: CommandType.StoredProcedure);

                    List<string> promoMatDesc = result.ToList();

                    return promoMatDesc;

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }


        private static async Task<List<string>> GetPromoBomMat(string mobile, string vkorg, string bomPrizeCode)
        {

            try
            {
                using (var con = new SqlConnection(connString))
                {

                    string sQuery = "[dis].[getBOMMaterialInfo]";
                    await con.OpenAsync();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", mobile);
                    param.Add("@VKORG", vkorg);
                    param.Add("@BOMPrizeCode", bomPrizeCode);

                    var result = await con.QueryAsync<string>(sQuery, param, commandType: CommandType.StoredProcedure);

                    List<string> promoMatDesc = result.ToList();

                    return promoMatDesc;

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //return new Task<PanelInfo>();
        }



        #endregion

    }
}


//string sql = "SELECT TOP 10 * FROM OrderDetails";

//using (var connection = new SqlConnection(FiddleHelper.GetConnectionStringSqlServerW3Schools()))
//{
//    var orderDetails = connection.QueryAsync<OrderDetail>(sql).Result.ToList();

//Console.WriteLine(orderDetails.Count());

//    FiddleHelper.WriteTable(orderDetails);
//}