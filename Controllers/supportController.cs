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
    public class supportController : ControllerBase
    {
        private readonly IConverter _converter;

        private readonly IWebHostEnvironment _webHostEnvironment;

        public supportController(IConverter converter, IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
            _converter = converter;
        }


        [Authorize]
        [HttpPost("get-support-cat-list", Name = "GetSupportCatList")]
        public async Task<IActionResult> GetSupportCatList()
        {
            //try
            //{
            //    string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

            //    List<SupportCatList> ticketList = await DataIntract.GetSupportCatList(mobile);

            //    return Content(JsonSerializer.Serialize(ticketList));
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}


            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<SupportCatList> ticketList = await DataIntract.GetSupportCatList(mobile);

                return Content(fastJSON.JSON.ToJSON(new ResultMessage<List<SupportCatList>> { Success =true, Data =ticketList, Message = "", ResultCode = ticketList.Count }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }

        }



        [Authorize]
        [HttpPost("get-support-ticket-list", Name = "GetSupportTicketList")]
        public async Task<IActionResult> GetSupportTicketList()
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;


                List<SupportTicket> ticketList = await DataIntract.GetSupportTicketList(mobile);

                return Content(fastJSON.JSON.ToJSON(new ResultMessage<List<SupportTicket>> { Success = true, Data = ticketList, Message = "", ResultCode = ticketList.Count }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }

            //try
            //{
            //    string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

            //    List<SupportTicket> ticketList = await DataIntract.GetSupportTicketList(mobile);

            //    return Content(JsonSerializer.Serialize(ticketList));
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}
        }


        [Authorize]
        [HttpPost("insert-support-ticket", Name = "InsertSupportTicket")]
        public async Task<IActionResult> InsertSupportTicket([FromBody] SupportTicket ticket)
        {



            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                ResultMessage r= await DataIntract.InsertSupportTicket(mobile, ticket.Memo, ticket.CatRef,ticket.DocRef);



                return Content(JsonSerializer.Serialize(r));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }




        [Authorize]
        [HttpPost("get-related-visitor", Name = "GetRelatedVisitor")]
        public async Task<IActionResult> GetRelatedVisitor()
        {


            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;


                List<CustomerVisitorInfo> vistiorList = await DataIntract.GetRelatedVisitor(mobile);

                return Content(fastJSON.JSON.ToJSON(new ResultMessage<List<CustomerVisitorInfo>> { Success = true, Data = vistiorList, Message = "", ResultCode = vistiorList.Count }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }

            //try
            //{
            //    string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

            //    List<CustomerVisitorInfo> ticketList = await DataIntract.GetRelatedVisitor(mobile);

            //    return Content(JsonSerializer.Serialize(ticketList));
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}
        }


        [Authorize]
        [HttpPost("get-basket-list/{BasketRef}", Name = "GetBasketList")]
        public async Task<IActionResult> GetBasketList(string BasketRef)
        {


            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;


                List<BasketCat> basketList = await DataIntract.GetBasketMaterial(mobile, BasketRef);

                return Content(fastJSON.JSON.ToJSON(new ResultMessage<List<BasketCat>> { Success = true, Data = basketList, Message = "", ResultCode = basketList.Count }, new JSONParameters() { UseExtensions = false }));
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));
            }

            //try
            //{
            //    string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

            //    List<CustomerVisitorInfo> ticketList = await DataIntract.GetRelatedVisitor(mobile);

            //    return Content(JsonSerializer.Serialize(ticketList));
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}
        }


    }
}
