using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CClub.API.Models;
using CCLUB.API.Logic;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace CCLUB.API.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class ticketController : ControllerBase
    {
        private readonly IConverter _converter;

        private readonly IWebHostEnvironment _webHostEnvironment;

        public ticketController(IConverter converter, IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
            _converter = converter;
        }


        [Authorize]
        [HttpPost("get-ticket-list", Name = "GetTicketList")]
        public async Task<IActionResult> GetTicketList()
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<Ticket> ticketList = await DataIntract.GetTicketList(mobile);

                return Content(JsonSerializer.Serialize(ticketList));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [Authorize]
        [HttpPost("get-deprtment-list", Name = "GetDepartmentList")]
        public async Task<IActionResult> GetDepartmentList()
        {
            try
            {
                //string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<Department> departmentList = await DataIntract.GetDepartmentList();

                return Content(JsonSerializer.Serialize(departmentList));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        [Authorize]
        [HttpPost("get-priority-list", Name = "GetPriorityList")]
        public async Task<IActionResult> GetPriorityList()
        {
            try
            {
                //string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<Priority> departmentList = await DataIntract.GetPriorityList();

                return Content(JsonSerializer.Serialize(departmentList));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [Authorize]
        [HttpPost("insert-ticket", Name = "InsertTicket")]
        public async Task<IActionResult> InsertTicket([FromBody] NewTicket ticket)
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                ResultMessage r= await DataIntract.InsertTicket(mobile, ticket.Title, ticket.DepartmentID, ticket.PriorityID, ticket.Issue, ticket.FileRef);



                return Content(JsonSerializer.Serialize(r));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [Authorize]
        [HttpPost("get-message/{ticketRef}", Name = "GetMessage")]
        public async Task<IActionResult> GetMessage(string ticketRef)
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                List<TicketMessage> messageList = await DataIntract.GetTicketMessageList(mobile, int.Parse(ticketRef));

                return Content(JsonSerializer.Serialize(messageList));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [Authorize]
        [HttpPost("insert-message", Name = "InsertMessage")]
        public async Task<IActionResult> InsertMessage([FromBody] NewTicketMessage message)
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                ResultMessage r = await DataIntract.InsertNewTicketMessage(mobile, message.TicketID, message.FileRef, message.Message, message.ReplyRef);

                return Content(JsonSerializer.Serialize(r));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        [Authorize]
        [HttpPost("delete-message/{messageRef}", Name = "DeleteMessage")]
        public async Task<IActionResult> DeleteMessage(int messageRef)
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;
               
                ResultMessage r = await DataIntract.DeleteTicketMessage(mobile, messageRef);

                return Content(JsonSerializer.Serialize(r));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [Authorize]
        [HttpPost("close-ticket/{ticketRef}", Name = "CloseTicket")]
        public async Task<IActionResult> CloseTicket(int TicketRef)
        {
            try
            {
                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                ResultMessage r = await DataIntract.CloseTicket(mobile, TicketRef);

                return Content(JsonSerializer.Serialize(r));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [Authorize]
        [HttpPost("get-ticket-attachment-image/{messageRef}/{resRef}")]
        public async Task<IActionResult> GetTicketAttachmentImage(int messageRef ,int resRef)
        {


            try
            {

                string mobile = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;

                ResultMessage n = await DataIntract.IsValidMessageAttachRef(mobile, messageRef, resRef);

                if (n.Success && resRef > 0)
                {
                    // var path = Path.Combine(Directory.GetCurrentDirectory(), "DocStore", rec.keyData);
                    //  Byte[] b = System.IO.File.ReadAllBytes(@"E:\\Test.jpg");   // You can use your own method over here.         

                    // return File(b, "image/jpeg");
                    return Content(DataIntract.ToBase64ImageString(DataIntract.GetFileFromDB(resRef, mobile).DataFile));

                }
                else
                {
                    return Content(JsonSerializer.Serialize(new ResultMessage() { Success = false, Message = "خطا در دریافت فایل", ResultCode = 10 }));
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }

        }



    }
}
