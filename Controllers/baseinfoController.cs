using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CClub.API.Models;
using CClub.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Principal;
using Microsoft.AspNetCore.DataProtection;
using System.Security.Claims;
using Swashbuckle.AspNetCore.Annotations;




namespace CClub.API.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class baseinfoController : ControllerBase
    {
        private IBaseInfoService _Baseinfo;


        public baseinfoController(IBaseInfoService BaseInfoService)

        {
            _Baseinfo = BaseInfoService;

        }


        [HttpGet("menu")]
        [SwaggerOperation(Summary = "لیست منو ", Description = " ")]
        [SwaggerResponse(200, "I guess everything worked")]
        [SwaggerResponse(400, "BAD REQUEST")]


        public string GetMenu()
        {
            //try
            //{
                var menu = _Baseinfo.GetMenu();
                return menu;

          //  }
            //catch
            //{
            //    return NotFound();

            //}
        }

        [HttpGet("content")]
        [SwaggerOperation(Summary = "لیست اطلاعات ", Description = " ")]
        [SwaggerResponse(200, "I guess everything worked")]
        [SwaggerResponse(400, "BAD REQUEST")]


        public string GetContent()
        {

            var content = _Baseinfo.GetContent();
            return content;
        }
    }
}