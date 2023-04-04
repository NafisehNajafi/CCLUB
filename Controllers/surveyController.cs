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
    public class surveyController : ControllerBase
    {
        private readonly IConverter _converter;

        private readonly IWebHostEnvironment _webHostEnvironment;

        public surveyController(IConverter converter, IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
            _converter = converter;
        }


        #region Survey
        [Authorize]
        [HttpPost("get-survey-list", Name = "GetSurveyList")]
        public async Task<IActionResult> GetSurveyList()
        {
            try
            {
               string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<Survey> surveytList = await DataIntract.GetSurveyList(mobile);

                // return Content(JsonSerializer.Serialize(surveytList));
                return Content(fastJSON.JSON.ToJSON(new ResultMessage<List<Survey>> { Success = true, Data = surveytList, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }
        }


    
            [Authorize]
            [HttpPost("get-survey-question-list/{SurveyRef}", Name = "GetSurveyQuestionList")]
            public async Task<IActionResult> GetSurveyQuestionList(int SurveyRef)
            {
                try
            {
                List<SurveyQuestion> surveytList = await DataIntract.GetSurveyQuestionList(SurveyRef);

                // return Content(JsonSerializer.Serialize(surveytList));
                return Content(fastJSON.JSON.ToJSON(new ResultMessage<List<SurveyQuestion>> { Success = true, Data = surveytList, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }
        }


        [Authorize]
        [HttpPost("get-survey-question-answer-list/{SurveyRef}", Name = "GetSurveyQuestionAnswerList")]

        public async Task<IActionResult> GetSurveyQuestionAnswerList(int SurveyRef)
        {

            try
            {
                List<SurveyQuestion> surveytList = await DataIntract.GetSurveyQuestionList(SurveyRef);
                List<SurveyQuestionItem> surveyOptionList = await DataIntract.GetAllSurveyQuestionItemList(SurveyRef);
                List<SurveyAtom> surveyAtom = new List<SurveyAtom>();

                foreach (SurveyQuestion q in surveytList)
                {

                    List<SurveyQuestionItem> optionList = surveyOptionList.Where(i => i.HdrRef == q.ID).ToList();
                   
                        surveyAtom.Add(new SurveyAtom() { ID=q.ID , SurveyRef=q.SurveyRef , QuestionNo=q.QuestionNo ,
                            QuestionText=q.QuestionText , QuestionTypeRef=q.QuestionTypeRef,
                            IsForce=q.IsForce , Comment=q.Comment, Options = optionList });

                }


                // return Content(JsonSerializer.Serialize(surveytList));
                return Content(fastJSON.JSON.ToJSON(new ResultMessage<List<SurveyAtom>> { Success = true, Data = surveyAtom, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }
        }


        [Authorize]
        [HttpPost("get-survey-question-item-list/{HdrRef}", Name = "GetSurveyQuestionItemList")]
        public async Task<IActionResult> GetSurveyQuestionItemList(int HdrRef)
        {
            try
            {
                List<SurveyQuestionItem> surveytList = await DataIntract.GetSurveyQuestionItemList(HdrRef);

                //  return Content(JsonSerializer.Serialize(surveytList));
                return Content(fastJSON.JSON.ToJSON(new ResultMessage<List<SurveyQuestionItem>> { Success = true, Data = surveytList, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }
        }


        [Authorize]
        [HttpPost("get-survey-all-question-item-list/{SurveyRef}", Name = "GetSurveyAllQuestionItemList")]
        public async Task<IActionResult> GetSurveyAllQuestionItemList(int SurveyRef)
        {
            try
            {
                List<SurveyQuestionItem> surveytList = await DataIntract.GetAllSurveyQuestionItemList(SurveyRef);

                //return Content(JsonSerializer.Serialize(surveytList));
                return Content(fastJSON.JSON.ToJSON(new ResultMessage<List<SurveyQuestionItem>> { Success = true, Data = surveytList, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }
        }


        [Authorize]
        [HttpPost("save-survey-result", Name = "SaveSurveyResult")]
        public async Task<IActionResult> SaveSurveyResult([FromBody] List<SurveyDto> surveyDto)
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                ResultMessage r = await DataIntract.InsertSurveyResult(mobile, fastJSON.JSON.ToJSON( surveyDto, new JSONParameters() { UseExtensions = false }));

                //   return Content(JsonSerializer.Serialize(r));
                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = r.Success, Message = r.Message, ResultCode = r.ResultCode }));
            }
            catch (Exception ex)
            {
                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = false, Message = "خطا در ارسال نتایج نظرسنجی", ResultCode = -10 }));
            }
        }



        [Authorize]
        [HttpPost("insert-survey-result/{DataJSON}", Name = "InsertSurveyResult")]
        public async Task<IActionResult> InsertSurveyResult(string DataJSON)
        {
            try
            {
                 string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                ResultMessage r= await DataIntract.InsertSurveyResult(mobile, DataJSON);

                //   return Content(JsonSerializer.Serialize(r));
                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = r.Success, Message = r.Message, ResultCode = r.ResultCode}));
            }
            catch (Exception ex)
            {
                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = false, Message = "خطا در ارسال نتایج نظرسنجی", ResultCode = -10 }));
            }
        }


        #endregion
        [Authorize]
        [HttpPost("set-product-fav/{Material}/{Unset}", Name = "SetProductFav")]
        public async Task<IActionResult> SetProductFav(string Material , bool Unset)
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                ResultMessage r = await DataIntract.SetFav(mobile, Material , Unset );

                //   return Content(JsonSerializer.Serialize(r));
                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = r.Success, Message = r.Message, ResultCode = r.ResultCode }));
            }
            catch (Exception ex)
            {
                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = false, Message = "خطا در نشان گذاری", ResultCode = -10 }));
            }
        }

        [Authorize]
        [HttpPost("get-my-fav-list", Name = "GetMyFavList")]
        public async Task<IActionResult> GetMyFavList()
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;
                List<MyFav> favList = await DataIntract.GetMyFavList(mobile);

                //return Content(JsonSerializer.Serialize(surveytList));
                return Content(fastJSON.JSON.ToJSON(new ResultMessage<List<MyFav>> { Success = true, Data = favList, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }


        }


        [Authorize]
        [HttpPost("get-order-survey", Name = "GetOrderSurvey")]
        public async Task<IActionResult> GetOrderSurvey()
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;
                List<OrderSurvey> orderSurveyList = await DataIntract.GetOrderSurvey(mobile);

                //return Content(JsonSerializer.Serialize(surveytList));
                return Content(fastJSON.JSON.ToJSON(new ResultMessage<List<OrderSurvey>> { Success = true, Data = orderSurveyList, Message = "", ResultCode = orderSurveyList.Count }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }


        }


        [Authorize]
        [HttpPost("insert-order-survey-result", Name = "InsertOrderSurveyResult")]
        public async Task<IActionResult> InsertOrderSurveyResult([FromBody] OrderSurveyResult OrderSurvy)
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                OrderSurveyResult r = await DataIntract.InsertOrderSurveyResult(mobile, fastJSON.JSON.ToJSON(OrderSurvy, new JSONParameters() { UseExtensions = false }));

                //   return Content(JsonSerializer.Serialize(r));
                return Content(JsonSerializer.Serialize(new ResultMessage<OrderSurveyResult> { Success = true, Message ="", ResultCode = 1, Data=r}));
            }
            catch (Exception ex)
            {
                return Content(JsonSerializer.Serialize(new ResultMessage() { Success = false, Message = "خطا در ارسال نتایج نظرسنجی", ResultCode = -10 }));
            }
        }


        #region Fav




        #endregion  

    }

}
