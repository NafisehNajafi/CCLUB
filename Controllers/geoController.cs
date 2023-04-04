using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using CClub.API.Models;
using CCLUB.API.Logic;
using DinkToPdf.Contracts;
using fastJSON;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RestSharp;
using RestSharp.Authenticators;

namespace CCLUB.API.Controllers
{
    [Authorize(Policy = "ShouldNotBlocked")]
    [ApiController]
    [Route("/api/[controller]")]
    public class geoController : ControllerBase
    {
        private readonly IConverter _converter;

        private readonly IWebHostEnvironment _webHostEnvironment;
        public geoController(IConverter converter, IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
            _converter = converter;
        }

        [Authorize]
        [HttpPost("get-reverse-geo", Name = "GetReverseGeo")]
        public async Task<IActionResult> GetReverseGeo([FromBody] Cord cord)
        {
            //return axios.get("https://map.ir/reverse/no?lat=" + lat + "&lon=" + long, {
            //headers:
            //    {
            //        'x-api-key': 'eyJ0eXAiOiJKV1QiLCJhbGciOiJSUzI1NiIsImp0aSI6IjQwZGQ4MzMxNWFmMWM1ZjJmMWY3ZDQzODI5ZGM2NTdkYjBiMmI2NjQxYjhkMDliNzk0YWJmOTRjMTg4ZmYyNjU4MWE1MzkzNzc0YzYxN2NlIn0.eyJhdWQiOiIxMTIxNCIsImp0aSI6IjQwZGQ4MzMxNWFmMWM1ZjJmMWY3ZDQzODI5ZGM2NTdkYjBiMmI2NjQxYjhkMDliNzk0YWJmOTRjMTg4ZmYyNjU4MWE1MzkzNzc0YzYxN2NlIiwiaWF0IjoxNjAyNzkxNDgyLCJuYmYiOjE2MDI3OTE0ODIsImV4cCI6MTYwNTI5NzA4Miwic3ViIjoiIiwic2NvcGVzIjpbImJhc2ljIl19.pnjnj-EgCMrDwlVm61DJwQzNJBe1v53tULK7cgBhUc3y4WONBvvpEyi6g71qzkIp22Fp2lljIbSqQiE-wxyqhfxEDm2-4-c88lL2l2NJN7NT4v8BJwTobFosG8_LRmxlH2A587zBsVplCqGiM-_-TVWw4u185UlvhJQrrMEWvZ9JjuP7QxQdo0hxxs-UgMt5F2727Leig0BqltKs_yWFPz1-xseQ42lbVmLvgQQGhp4o_MnRcWmgNJnuJDGRziNvsCiJ7dJ1_t03dAtSFPEKkTdFAGcl4Aof7NF-_ttSLqh22_8pzB9HZiLINuHbtetnhowpxGs-p7CLrTcFMTFDrg'
            //}
            //});

            try
            {
                var client = new RestClient("https://map.ir/reverse/");
                    client.AddDefaultHeader("x-api-key", "eyJ0eXAiOiJKV1QiLCJhbGciOiJSUzI1NiIsImp0aSI6IjQwZGQ4MzMxNWFmMWM1ZjJmMWY3ZDQzODI5ZGM2NTdkYjBiMmI2NjQxYjhkMDliNzk0YWJmOTRjMTg4ZmYyNjU4MWE1MzkzNzc0YzYxN2NlIn0.eyJhdWQiOiIxMTIxNCIsImp0aSI6IjQwZGQ4MzMxNWFmMWM1ZjJmMWY3ZDQzODI5ZGM2NTdkYjBiMmI2NjQxYjhkMDliNzk0YWJmOTRjMTg4ZmYyNjU4MWE1MzkzNzc0YzYxN2NlIiwiaWF0IjoxNjAyNzkxNDgyLCJuYmYiOjE2MDI3OTE0ODIsImV4cCI6MTYwNTI5NzA4Miwic3ViIjoiIiwic2NvcGVzIjpbImJhc2ljIl19.pnjnj-EgCMrDwlVm61DJwQzNJBe1v53tULK7cgBhUc3y4WONBvvpEyi6g71qzkIp22Fp2lljIbSqQiE-wxyqhfxEDm2-4-c88lL2l2NJN7NT4v8BJwTobFosG8_LRmxlH2A587zBsVplCqGiM-_-TVWw4u185UlvhJQrrMEWvZ9JjuP7QxQdo0hxxs-UgMt5F2727Leig0BqltKs_yWFPz1-xseQ42lbVmLvgQQGhp4o_MnRcWmgNJnuJDGRziNvsCiJ7dJ1_t03dAtSFPEKkTdFAGcl4Aof7NF-_ttSLqh22_8pzB9HZiLINuHbtetnhowpxGs-p7CLrTcFMTFDrg");
             
                var request = new RestRequest("no?lat=" + cord.lat + "&lon=" + cord.lng);
                var response = await client.GetAsync(request);

                if ( response.IsSuccessful)
                {
                    ReverseGeo revGeo = fastJSON.JSON.ToObject<ReverseGeo>(response.Content);
                    return Content(JSON.ToJSON(new ResultMessage<ReverseGeo> { Success = true, Data = revGeo, Message = "", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
                }
                else
                {
                    return Content(JSON.ToJSON(new ResultMessage { Success = false, Data = "", Message = "Service Error!", ResultCode = 1 }, new JSONParameters() { UseExtensions = false }));
                }
               
               
               
            }
            catch (Exception ex)
            {
                return Content(fastJSON.JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }
        }

    }

}
