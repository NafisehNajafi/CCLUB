using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using BotDetect;
using BotDetect.C5;
using CClub.API.Models;
using CCLUB.API.Logic;
using CCLUB.API.Services;
using DinkToPdf.Contracts;
using fastJSON;
using Ganss.XSS;
using Microsoft.AspNetCore.Authorization;
//using HotChocolate.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using PersianTools.Core;

namespace CCLUB.API.Controllers
{
    [Authorize(Policy = "ShouldNotBlocked")]
    [ApiController]
    [Route("/api/[controller]")]
    public class panelController : ControllerBase

    {
        private readonly IStringLocalizer<panelController> stringLocalizer;
        private readonly IStringLocalizer<SharedResource> sharedResourceLocalizer;

        private readonly IConverter _converter;

        private readonly IWebHostEnvironment _webHostEnvironment;

        public panelController(IConverter converter, IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
            _converter = converter;
        }



        #region Overview
        [Authorize]
        [HttpPost("get-panel-info", Name = "GetPanelInfo")]
        public async Task<IActionResult> GetPanelInfo()
        {
            PanelInfo panelInfo = new PanelInfo();
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;
                
                panelInfo = await DataIntract.GetPanelInfo(mobile);
                panelInfo.AuditState = await DataIntract.GetAuditState(mobile);

                //  return Content(JsonSerializer.Serialize(panelInfo));
                CCLUB.API.Logic.DataIntract.InsertAuthLog(HttpContext.GetRemoteIPAddress().ToString(), panelInfo.RealName, "-", mobile, "get-panel-info");
                return Content(JSON.ToJSON(new ResultMessage<PanelInfo> { Success = true, Data = panelInfo, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }
        }

        [Authorize]
        [HttpPost("get-announcement-header", Name = "GetAnnouncement")]
        public async Task<IActionResult> GetAnnouncement()
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<Announcement> announcement = await DataIntract.GetAnnouncement(mobile);

                // return Content(JsonSerializer.Serialize(announcement));
                return Content(fastJSON.JSON.ToJSON(new ResultMessage<List<Announcement>> { Success = true, Data = announcement, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }
        }

        [Authorize]
        [HttpPost("get-announcement-item/{id}", Name = "GetAnnouncementItem")]
        public async Task<IActionResult> GetAnnouncementItem(int id)
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                AnnouncementItem announcementItem = await DataIntract.GetAnnouncementItem(id);

                //return Content(JsonSerializer.Serialize(announcementItem));
                return Content(fastJSON.JSON.ToJSON(new ResultMessage<AnnouncementItem> { Success = true, Data = announcementItem, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }
        }


        [Authorize]
        [HttpPost("get-cities", Name = "GetCities")]
        public async Task<IActionResult> GetCities()
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<CityItem> cities = await DataIntract.GetCities();

                //return Content(JsonSerializer.Serialize(announcementItem));
                return Content(fastJSON.JSON.ToJSON(new ResultMessage<List<CityItem>> { Success = true, Data = cities, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }
        }


        [Authorize]
        [HttpPost("get-provinces", Name = "GetProvinces")]
        public async Task<IActionResult> GetProvinces()
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<CityItem> cities = await DataIntract.GetProvinces();

                //return Content(JsonSerializer.Serialize(announcementItem));
                return Content(fastJSON.JSON.ToJSON(new ResultMessage<List<CityItem>> { Success = true, Data = cities, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }
        }


        [Authorize]
        [HttpPost("get-Months", Name = "GetMonths")]
        public IActionResult GetMonths()
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                string[] MonthList = new string[12]
                {
                    
                    "فروردین",
                    "اردیبهشت",
                    "خرداد",
                    "تیر",
                    "مرداد",
                    "شهریور",
                    "مهر",
                    "آبان",
                    "آذر",
                    "دی",
                    "بهمن",
                    "اسفند"
                };


                PersianDateTime pt = new PersianDateTime(DateTime.Now);
                List<MonthItem> monthList = new List<MonthItem>();
                int n = 2;
                for (int y = pt.Year-n; y <= pt.Year ; y++) {
                    int i = 0;
                    foreach (string month in MonthList)
                    {
                        i++;
                        monthList.Add(new MonthItem { ID=int.Parse(y.ToString() +i.ToString()), Year = y, Month =i, Title = month + ' ' + y.ToString(), IsCurrent = (y == pt.Year && i == pt.Month) });
                    }
                }
               
               

                //return Content(JsonSerializer.Serialize(announcementItem));
                return Content(fastJSON.JSON.ToJSON(new ResultMessage<List<MonthItem>> { Success = true, Data = monthList, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }
        }


        [Authorize]
        [HttpPost("get-address-list", Name = "GetAddressList")]
        public async Task<IActionResult> GetAddressList()
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<AddressModel> addressList = await DataIntract.GetAddressList(mobile);

                //return Content(JsonSerializer.Serialize(announcementItem));
                return Content(fastJSON.JSON.ToJSON(new ResultMessage<List<AddressModel>> { Success = true, Data = addressList, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }
        }

        [Authorize]
        [HttpPost("save-address", Name = "save-address")]
        public async Task<IActionResult> SaveAddress([FromBody] AddressModel address)
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                ResultMessage r = await DataIntract.InsertAddress(mobile, address);


                return Content(fastJSON.JSON.ToJSON(r, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }
        }

        [Authorize]
        [HttpPost("remove-address/{addressID}", Name = "remove-address")]
        public async Task<IActionResult> RemoveAddress(int addressID)
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                ResultMessage r = await DataIntract.RemoveAddress(mobile, addressID);


                return Content(fastJSON.JSON.ToJSON(r, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }
        }


        [Authorize]
        [HttpPost("get-content", Name = "GetContent")]
        public async Task<IActionResult> GetContent()
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<ContentItem> contentList = await DataIntract.GetContent(mobile);

                //return Content(JsonSerializer.Serialize(announcementItem));
                return Content(fastJSON.JSON.ToJSON(new ResultMessage<List<ContentItem>> { Success = true, Data = contentList, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }
        }

        #endregion


        #region PurchaseRecords

        [Authorize]
        [HttpPost("get-purchase-records", Name = "GetPurchaseRecords")]
        public async Task<IActionResult> GetPurchaseRecords()
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<PurchaseRecordsOverview> purchaseitems = await DataIntract.GetPurchaseRecords(mobile);

                //  return Content(JsonSerializer.Serialize(purchaseitems));

                return Content(JSON.ToJSON(new ResultMessage<List<PurchaseRecordsOverview>> { Success = true, Data = purchaseitems, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));

            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }
        }


        [Authorize]
        [HttpPost("get-purchase-details/{type}/{OrderNO}", Name = "GetPurchaseDetails")]
        public async Task<IActionResult> GetPurchaseDetails(int type, string OrderNO)
        {
            
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                PurchaseDetails pd = await DataIntract.GetPurchaseDetails(mobile, OrderNO, type);

                //return Content(JsonSerializer.Serialize(pd));

                return Content(JSON.ToJSON(new ResultMessage<PurchaseDetails> { Success = true, Data = pd, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));

            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }
        }


        [Authorize]
        [HttpPost("get-purchase-recordsV2", Name = "GetPurchaseRecordsV2")]
        public async Task<IActionResult> GetPurchaseRecordsV2([FromBody] RangeDate RangeDate)
        {

            //RangeDate r = new RangeDate();

            //r.from.day = 1;
            //r.from.year = 1390;
            //r.from.month = 4;

            //ValueKind = Object : "{"RangeDate":{"from":{"year":1399,"month":1,"day":10},"to":{"year":1399,"month":7,"day":10}}}"

            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<PurchaseRecordsOverviewV2> purchaseitems = await DataIntract.GetPurchaseRecordsV2(mobile, RangeDate.from.year + "/" + RangeDate.from.month.ToString("D2") + "/" + RangeDate.from.day.ToString("D2"), RangeDate.to.year + "/" + RangeDate.to.month.ToString("D2") + "/" + RangeDate.to.day.ToString("D2"));

                // return Content(JsonSerializer.Serialize(purchaseitems));

                return Content(JSON.ToJSON(new ResultMessage<List<PurchaseRecordsOverviewV2>> { Success = true, Data = purchaseitems, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));

            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }
        }


        [Authorize]
        [HttpPost("get-purchase-detailsV2/{type}/{OrderNO}/{ResultType}", Name = "GetPurchaseDetailsV2")]
        public async Task<IActionResult> GetPurchaseDetailsV2(int type, string OrderNO, int ResultType)
        {

            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                PurchaseDetails pd = await DataIntract.GetPurchaseDetailsV2(mobile, OrderNO, type, ResultType);

                // return Content(JsonSerializer.Serialize(pd));

                return Content(JSON.ToJSON(new ResultMessage<PurchaseDetails> { Success = true, Data = pd, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));

            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }
        }

        //[Authorize]
        //[HttpPost("get-full-purchase-detail-items/{docType}", Name = "GetFullPurchaseDetailItems")]
        //public async Task<IActionResult> GetFullPurchaseDetailItems(int docType)
        //{

        //    try
        //    {
        //        string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

        //        List<PurchaseItem> pd = await DataIntract.GetFullPurchaseDetailsRecords(mobile, docType);

        //        // return Content(JsonSerializer.Serialize(pd));

        //        return Content(JSON.ToJSON(new ResultMessage<List<PurchaseItem>> { Success = true, Data = pd, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));

        //    }
        //    catch (Exception ex)
        //    {
        //        return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

        //    }
        //}

        [Authorize]
        [HttpPost("get-search-link-data/{linkParam}/{typeRef}", Name = "GetSerachLinkData")]
        public async Task<IActionResult> GetSerachLinkData(string linkParam, string typeRef)
        {
           
            try
            {

                
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                String json_string = await DataIntract.GetSearchViewLink(mobile,linkParam);

                switch (int.Parse(typeRef))
                {
                    case 1:
                       List<BrandMatGroup> obj= json_string.Length > 0 ? JSON.ToObject<List<BrandMatGroup>>(json_string) : new List<BrandMatGroup>();
                        return Content(JSON.ToJSON(new ResultMessage<List<BrandMatGroup>> { Success = true, Data = obj, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));


                    default:

                        return Content(JSON.ToJSON(new ResultMessage { Success = true,Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));

                }

                


            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }
        }

        [Authorize]
        [HttpPost("get-union-purchase-records", Name = "GetUnionPurchaseRecords")]
        public async Task<IActionResult> GetUnionPurchaseRecords()
        {
            /*type: 0|1 => در حال پردازش  */
            /*type: 2 => فاکتور شده */

            try
            {

                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;




                String json_string = await DataIntract.GetFullPurchase(mobile);


                List<FullPurchaseRecord> obj = json_string.Length > 0 ? JSON.ToObject<List<FullPurchaseRecord>>(json_string) : new List<FullPurchaseRecord>();

                return Content(JSON.ToJSON(new ResultMessage<List<FullPurchaseRecord>> { Success = true, Data = obj, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));

            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }
        }

        [Authorize]
        [HttpPost("get-purchase-records-by-range/{state}/{from}/{fetchCount}", Name = "GetPurchaseRecordsByRange")]
        public async Task<IActionResult> GetPurchaseRecordsByRange(int state,int from , int fetchCount)
        {
            /*type: 0|1 => در حال پردازش  */
            /*type: 2 => فاکتور شده */

            try
            {

                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;




                String json_string = await DataIntract.GetPurchaseByRange(mobile, state , from , fetchCount, false);


                List<FullPurchaseRecord> obj = json_string.Length > 0 ? JSON.ToObject<List<FullPurchaseRecord>>(json_string) : new List<FullPurchaseRecord>();

                return Content(JSON.ToJSON(new ResultMessage<List<FullPurchaseRecord>> { Success = true, Data = obj, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));

            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }
        }


        [Authorize]
        [HttpPost("get-purchase-records-by-id/{orderNo}/{state}", Name = "GetPurchaseRecordsByID")]
        public async Task<IActionResult> GetPurchaseRecordsByRange(int orderNo, int state)
        {
            /*type: 0|1 => در حال پردازش  */
            /*type: 2 => فاکتور شده */

            try
            {

                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;




                String json_string = await DataIntract.GetPurchaseByID(mobile,orderNo, state);


                List<FullPurchaseRecord> obj = json_string.Length > 0 ? JSON.ToObject<List<FullPurchaseRecord>>(json_string) : new List<FullPurchaseRecord>();

                return Content(JSON.ToJSON(new ResultMessage<List<FullPurchaseRecord>> { Success = true, Data = obj, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));

            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }
        }

        

        [Authorize]
        [HttpPost("get-purchase-records-stat", Name = "GetPurchaseRecordsStat")]
        public async Task<IActionResult> GetPurchaseRecordsStat()
        {
            /*type: 0|1 => در حال پردازش  */
            /*type: 2 => فاکتور شده */

            try
            {

                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;




               List<OrderStat> orderStat = await DataIntract.GetPurchaseStat(mobile);


                return Content(JSON.ToJSON(new ResultMessage<List<OrderStat>> { Success = true, Data = orderStat, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));

            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }
        }



        [Authorize]
        [HttpGet("get-purchase-details-pdf/{type}/{OrderNO}", Name = "GetPurchaseDetailsPDF")]
        //[Route("Stream")]
        public async Task<IActionResult> GetPurchaseDetailsPDF(int type, string OrderNO) //GenPDF(int type, string OrderNO)
        {

            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;
                // string mobile = "09125608740";
                PurchaseDetails pd = await DataIntract.GetPurchaseDetails(mobile, OrderNO, type);



                byte[] byteResult = new Logic.PDFService(_converter).Html2Pdf(CreateHTMLFromPurchaseRecords(pd));


                //MemoryStream stream = new MemoryStream();
                //stream.Write(byteResult, 0, byteResult.Length);

                //   if (stream == null)
                // return NotFound(); // returns a NotFoundResult with Status404NotFound response.

                string mimeType = "application/pdf";
                return new FileContentResult(byteResult, mimeType)
                {
                    //FileDownloadName = "FileasStream.pdf"
                };

                // return Content(JsonSerializer.Serialize(pd));
            }
            catch (Exception ex)
            {
                throw ex;
            }

            // Logic.Utilities.Html2Print();
            //return Ok("YES!");

        }




        private string CreateHTMLFromPurchaseRecords(PurchaseDetails pd)
        {


            string jqPath = @"file:///" + _webHostEnvironment.ContentRootPath + @"\resources\jquery.min.js";                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            //string cssPath = @"" + _webHostEnvironment.ContentRootPath + @"\resources\fonts\font.css";

            string jsPath = @"file:///" + _webHostEnvironment.ContentRootPath + @"\resources\qrcode.min.js";

            string qrCodePlaceHolder = "<div id='qrcode' style='width:100px; height:100px; margin-top:15px;'></div>";

            string qrcontent = "https://club.sayesaman.com/ui/e-doc/" + pd.T2.QrCode;

            string style = "<style>body *{font-family:'IRANSansWeb(FaNum)';font-size:12px;} #purch-table { border-collapse: collapse; width: 100%; } #purch-table td , #purch-table th{ border: 1px solid black; padding:5px;} </style>";
            //string Html = "<html dir='rtl'><head><link href='" + cssPath + "' rel='stylesheet' type='text/css' media='screen'></head><body>" + style + " <Table>";
            string Html = "<html dir='rtl'><head><script type='text/javascript' src='" + jqPath + "'></script><script type='text/javascript' src='" + jsPath + "'></script></head><body><script>$( document ).ready(function() { var qrcode = new QRCode(document.getElementById('qrcode'), { width : 100, height : 100 });qrcode.makeCode('" + qrcontent + "'); });</script>" + style + "<Table>";
            string tr = string.Format("<tr><td>{0}</td><td><div style='text-align:center;font-size:13px !important;'>{1}</div></td><td>{2}</td></tr>", pd.T2.InvoiceInfo + "<br />" + pd.T2.VoucherInfo + "<br />" + pd.T2.OrderInfo + "<br />" + pd.T2.TypeText, pd.T1.Title, qrCodePlaceHolder);
            tr += string.Format("<tr><td colspan='3' style='border-top:1px solid black;border-bottom:1px solid black;'>{0}</td></tr>", pd.T3.SalesInfo);
            tr += string.Format("<tr><td colspan='3' style='border-bottom:1px solid black;'>{0}</td></tr>", pd.T4.PurchaseInfo);

            string items = "<tr><th>ردیف</th><th>کد کالا</th><th>شرح کالا</th><th>تعداد (واحد)</th><th>واحد جزء</th><th>مبلغ واحد/کل</th><th>مبلغ تخفیف</th><th>مالیات و عوارض</th><th>مبلغ (ریـال)</th></tr>";

            foreach (PurchaseItem itm in pd.Items)
            {
                items += "<tr><td>" + itm.key + "</td><td>" + itm.MaterialNumber + "</td><td>" + itm.MaterialInfo + "</td><td>" + itm.UnitInfo + "</td><td>" + itm.SaleUnitInfo + "</td><td>" + itm.Amount + "</td><td>" + itm.Discount + "</td><td>" + itm.Tax + "</td><td>" + itm.NetAmount + "</td></tr>";
            }
            items += "<tr><td colspan='5'>جمع</td><td>" + pd.T6.TotalAmount + "</td><td>" + pd.T6.TotalDiscount + "</td><td>" + pd.T6.TotalTax + "</td><td>" + pd.T6.TotalNetAmount + "</td></tr>";

            items += "<tr><td colspan='7'>" + pd.T6.WordAmount + "</td><td>مبلغ قابل پرداخت</td><td>" + pd.T6.TotalNetAmount + "</td></tr>";

            tr += string.Format("<tr><td colspan='3'><table id='purch-table'>{0}</table></td></tr>", items);


            tr += "<tr><td colspan='3'>" + pd.T7.Cash + "</td></tr>";
            tr += "<tr><td colspan='3'>" + pd.T7.Pos + "</td></tr>";
            tr += "<tr><td colspan='3'>" + pd.T7.DayCheque + "</td></tr>";
            tr += "<tr><td colspan='3' style='border-top:1px solid black'>" + pd.T7.InfoText + "</td></tr>";
            tr += "<tr><td colspan='3' style='border-top:1px solid black'>" + pd.T7.AccountText + "</td></tr>";
            Html += tr + "</Table></body></html>";
            return Html;
        }




        #endregion

        #region Credit

        #endregion

        #region catalog


        //[Authorize]
        //[HttpPost("get-division-list", Name = "GetDivisionList")]
        //public async Task<IActionResult> GetDivisionList()
        //{

        //    try
        //    {
        //        string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

        //        List<SubDivision> division = await DataIntract.GetAllDivision(mobile);

        //        return Content(JSON.ToJSON(new ResultMessage<List<SubDivision>> { Success = true, Data = division, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
        //    }
        //    catch (Exception ex)
        //    {
        //        return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

        //    }
        //}


        //[Authorize]
        //[HttpPost("get-sub-division/{divisionRef}", Name = "GetSubDivision")]
        //public async Task<IActionResult> GetSubDivision(string divisionRef)
        //{

        //    try
        //    {
        //        string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

        //        List<BrandMatGroup> divList = await DataIntract.GetSubDivision(mobile, divisionRef);


        //        return Content(JSON.ToJSON(new ResultMessage<List<BrandMatGroup>> { Success = true, Data = divList, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
        //    }
        //    catch (Exception ex)
        //    {
        //        return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

        //    }
        //}

        [Authorize]
        [HttpPost("get-division-list", Name = "GetDivisionList")]
        public async Task<IActionResult> GetDivisionList()
        {

            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<Brand> brandList = await DataIntract.GetDivisionList(mobile);


                return Content(JSON.ToJSON(new ResultMessage<List<Brand>> { Success = true, Data = brandList, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }
        }


        [Authorize]
        [HttpPost("get-brand-list/{division?}", Name = "GetBrandList")]
        public async Task<IActionResult> GetBrandList(string division=null)
        {

            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<Brand> brandList = await DataIntract.GetBrandList(mobile, division);


                return Content(JSON.ToJSON(new ResultMessage<List<Brand>> { Success = true, Data = brandList, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }
        }


        [Authorize]
        [HttpPost("get-sub-brand/{brand}", Name = "GetSubBrand")]
        public async Task<IActionResult> GetSubBrand(string brand)
        {

            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<BrandMatGroup> brandList = await DataIntract.GetSubBrand(mobile, brand, -1, 0, 999999, "-1");


                return Content(JSON.ToJSON(new ResultMessage<List<BrandMatGroup>> { Success = true, Data = brandList, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }
        }


        [Authorize]
        [HttpPost("get-sub-brand-list", Name = "GetSubBrandList")]
        public async Task<IActionResult> GetSubBrand()
        {

            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

               // List<BrandMatGroup> brandList = await DataIntract.GetSubBrand(mobile, brand, -1, 0, 999999, "-1");
                List<SubBrand> brandList = await DataIntract.GetSubBrandList(mobile);


                return Content(JSON.ToJSON(new ResultMessage<List<SubBrand>> { Success = true, Data = brandList, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }
        }




        [Authorize]
        [HttpPost("get-brand-mat/{brand}/{subBrandId}/{from}/{to}", Name = "getBrandMat")]
        public async Task<IActionResult> GetBrandMat(string brand, int subBrandID, int from, int to)
        {

            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<BrandMatGroup> brandMat = await DataIntract.GetSubBrand(mobile, brand, subBrandID, from, to);



                return Content(JSON.ToJSON(new ResultMessage<List<BrandMatGroup>> { Success = true, Data = brandMat, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }
        }


        //[Authorize]
        //[HttpPost("get-division-mat/{groupRef}", Name = "getDivisionMat")]
        //public async Task<IActionResult> GetDivisionMat(int groupRef)
        //{

        //    try
        //    {
        //        string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

        //        List<BrandMatGroup> brandMat = await DataIntract.GetSubDivision(mobile, groupRef,0,9999);



        //        return Content(JSON.ToJSON(new ResultMessage<List<BrandMatGroup>> { Success = true, Data = brandMat, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
        //    }
        //    catch (Exception ex)
        //    {
        //        return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

        //    }
        //}



        [Authorize]
        [HttpPost("get-product-list-of-cat/{catID}", Name = "getProductListOfCat")]
        public async Task<IActionResult> GetProductListOfCat(string catID)
        {

            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<BrandMatGroup> brandMat = await DataIntract.GetSubBrand(mobile, null, -1, -1, -1, catID);



                return Content(JSON.ToJSON(new ResultMessage<List<BrandMatGroup>> { Success = true, Data = brandMat, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }
        }




        #endregion

        #region
        [Authorize]
        [HttpPost("serach-on/{term}", Name = "SearchOn")]
        public async Task<IActionResult> SearchOn(string term)
        {
            if (term.Length > 3)
            {

                try
                {
                    string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                    List<SearchResult> searchResultList = await DataIntract.DoSearch(mobile, term);


                    return Content(JSON.ToJSON(new ResultMessage<List<SearchResult>> { Success = true, Data = searchResultList, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
                }
                catch (Exception ex)
                {
                    return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

                }
            }
            else
            {
                return Content(JSON.ToJSON(new ResultMessage{ Success = true, Data = "", Message = "Less then expected length!", ResultCode = 0 }, new JSONParameters() { UseExtensions = false }));

            }
        }


        [Authorize]
        [HttpPost("search-result/{typeRef}/{type}/{term}/{link}", Name = "SearchResult")]
        public async Task<IActionResult> SearchResult(string typeRef, string type, string term, string link)
        {


          

            try
            {

                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;


                

                string json_string = await DataIntract.getSearchResult(mobile,typeRef , type , term , link);

                if (typeRef == "1")
                {
                    List<SearchType1Result> obj = json_string.Length > 0 ? JSON.ToObject<List<SearchType1Result>>(json_string) : new List<SearchType1Result>();
                    return Content(JSON.ToJSON(new ResultMessage<List<SearchType1Result>> { Success = true, Data = obj, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
                }

               else if (typeRef == "2")
                {
                    List<Cheque> obj = json_string.Length > 0 ? JSON.ToObject<List<Cheque>>(json_string) : new List<Cheque>();
                    return Content(JSON.ToJSON(new ResultMessage<List<Cheque>> { Success = true, Data = obj, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
                }

                else if (typeRef == "3" || typeRef == "4" || typeRef == "5" || typeRef == "6" || typeRef == "7")
                {
                   List<FullPurchaseRecord> obj = json_string.Length > 0 ? JSON.ToObject <List<FullPurchaseRecord>> (json_string) : new List <FullPurchaseRecord >();
                    return Content(JSON.ToJSON(new ResultMessage<List<FullPurchaseRecord>> { Success = true, Data = obj, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
                }


                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = "", Message = "TypeRef has not proper format!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));



            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }
        }






        #endregion

        #region promotion
        [Authorize]
        [HttpPost("get-promo-cat-list", Name = "GetPromoCatList")]
        public async Task<IActionResult> GetPromoCatList()
        {

            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<PromoCat> division = await DataIntract.GetPromoCatList(mobile);

                return Content(JSON.ToJSON(new ResultMessage<List<PromoCat>> { Success = true, Data = division, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }
        }

        [Authorize]
        [HttpPost("get-promo-sub-cat-list/{spart}", Name = "GetPromoSubCatList")]
        public async Task<IActionResult> GetPromoSubCatList(string spart)
        {

            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<PromoSubCat> division = await DataIntract.GetPromoSubCatList(mobile, spart);

                return Content(JSON.ToJSON(new ResultMessage<List<PromoSubCat>> { Success = true, Data = division, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }
        }


        [Authorize]
        [HttpPost("get-promo/{spart}/{ph2}", Name = "GetPromo")]
        public async Task<IActionResult> GetPromo(string spart, string ph2)
        {

            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<Promo> promoRaws = await DataIntract.GetPromo(mobile, spart, ph2);

                //var results = promoRaws.GroupBy(
                //            p => p.HdrCaptionRef,
                //            p => p.HdrCaption,
                //            (key, g) => new promo { HdrCaptionRef = key, Items = g.Select(x=>x.));

                


                return Content(JSON.ToJSON(new ResultMessage<List<Promo>> { Success = true, Data = promoRaws, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }
        }


        [Authorize]
        [HttpPost("get-promo-mat", Name = "GetPromoMat")]
        public async Task<IActionResult> GetPromoMat([FromBody] PromoMatRequest promoMatRequest)
        {

        

            string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

            try
            {
                PromoMat promoMats = await DataIntract.getCombinedPromoMat(mobile,promoMatRequest);

                return Content(JSON.ToJSON(new ResultMessage<PromoMat> { Success = true, Data = promoMats, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }
        }

      




        #endregion

    }
}


//var ListByOwner = list.GroupBy(l => l.Owner)
//                        .Select(lg =>
//                              new {
//                                  Owner = lg.Key,
//                                  Boxes = lg.Count(),
//                                  TotalWeight = lg.Sum(w => w.Weight),
//                                  TotalVolume = lg.Sum(w => w.Volume)
//                              });