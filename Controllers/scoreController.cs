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
    public class scoreController : ControllerBase
    {
        private readonly IConverter _converter;

        private readonly IWebHostEnvironment _webHostEnvironment;

        public scoreController(IConverter converter, IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
            _converter = converter;
        }


        [Authorize]
        [HttpPost("get-score-list", Name = "GetScoreList")]
        public async Task<IActionResult> GetScoreList()
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<Score> ScoreList = await DataIntract.GetScoreList(mobile);

                return Content(fastJSON.JSON.ToJSON(new ResultMessage<List<Score>> { Success = true, Data = ScoreList, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }
        }

        [Authorize]
        [HttpPost("get-coupon-list", Name = "GetCouponList")]
        public async Task<IActionResult> GetCouponList()
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<Coupon> CouponList = await DataIntract.GetCouponList(mobile);

                return Content(fastJSON.JSON.ToJSON(new ResultMessage<List<Coupon>> { Success = true, Data = CouponList, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }
        }


        [Authorize]
        [HttpPost("get-coupon-details/{giftRef}", Name = "GetCouponDetails")]
        public async Task<IActionResult> GetCouponDetails(int giftRef)
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                GiftDetails giftDetailList = await DataIntract.GetGiftDetails(mobile,giftRef);

                return Content(fastJSON.JSON.ToJSON(new ResultMessage<GiftDetails> { Success = true, Data = giftDetailList, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }
        }


        [Authorize]
        [HttpPost("issue-coupon/{giftRef}", Name = "SetCustGift")]
        public async Task<IActionResult> IssueCoupon(int giftRef)
        {
            try
            {
                Coupon resultData=null;
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                

                ResultMessage r = await DataIntract.SetCustGift(mobile, giftRef);

               

                //if (r.Success)
                //{
                //     resultData = await DataIntract.GetCoupon(mobile, giftRef);
                //}

                return Content(fastJSON.JSON.ToJSON(new ResultMessage<Coupon> { Success = r.Success, Data = resultData, Message = r.Message, ResultCode = r.ResultCode }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }
        }


        [Authorize]
        [HttpPost("get-score-rules", Name = "GetScoreRules")]
        public async Task<IActionResult> GetScoreRules()
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<ScoreRule> r = await DataIntract.GetScoreRules(mobile);

                return Content(fastJSON.JSON.ToJSON(new ResultMessage<List<ScoreRule>> { Success = true, Data = r, Message = "", ResultCode = r.Count }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }
        }


        

    }
}
