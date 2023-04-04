using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CClub.API.Models;
using CCLUB.API.Logic;
using DinkToPdf.Contracts;
using fastJSON;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;


namespace CCLUB.API.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class faqController : ControllerBase
    {
        private readonly IConverter _converter;

        private readonly IWebHostEnvironment _webHostEnvironment;

        public faqController(IConverter converter, IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
            _converter = converter;
        }


        [Authorize]
        [HttpPost("get-full-faq-list", Name = "GetFullFAQList")]
        public async Task<IActionResult> GetFullFAQList()
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<FaqCat> FAQCatList = await DataIntract.GetFAQCat(mobile);


                List<FullFaqList> FullFaqList = new List<FullFaqList>();

                foreach (FaqCat cat in FAQCatList)
                {
                    FullFaqList FullFAQ = new FullFaqList();
                    FullFAQ.ID=cat.ID;
                    FullFAQ.Title=cat.Title;

                    List<Faq> FAQList = await DataIntract.GetFAQ(mobile, cat.ID);
                    FullFAQ.FAQs = FAQList;

                    FullFaqList.Add(FullFAQ);

                }

                return Content(JSON.ToJSON(new ResultMessage<List<FullFaqList>> { Success = true, Data = FullFaqList, Message = "", ResultCode = FullFaqList.Count }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(JSON.ToJSON(new ResultMessage<List<FullFaqList>> { Success = false, Data = null, Message = "", ResultCode = 0 }, new JSONParameters() { UseExtensions = false }));
            }
        }

        [Authorize]
        [HttpPost("get-faqcat-list", Name = "GetFAQCatList")]
        public async Task<IActionResult> GetFAQCatList()
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<FaqCat> FAQCatList = await DataIntract.GetFAQCat(mobile);

                return Content(JsonSerializer.Serialize(FAQCatList));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [Authorize]
        [HttpPost("get-faq-list/{CatRef}", Name = "GetFAQList")]
        public async Task<IActionResult> GetFAQList(int CatRef)
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<Faq> FAQList = await DataIntract.GetFAQ(mobile,CatRef);

                return Content(JsonSerializer.Serialize(FAQList));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [Authorize]
        [HttpPost("insert-faq-stat/{faqref}/{response}", Name = "InsertFAQStat")]
        public async Task<IActionResult> InsertFAQStat(int FaqRef , int Response)
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                ResultMessage r = await DataIntract.InsertFAQStat(mobile,FaqRef , Response);

                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = r.Success, Message = r.Message, ResultCode = r.ResultCode }));
            }
            catch (Exception ex)
            {
                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = false, Message = "خطا در ثبت آمار", ResultCode = -10 }));
            }
        }

    }
}
