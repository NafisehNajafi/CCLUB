using CClub.API.Models;

using CClub.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Swashbuckle.AspNetCore.Annotations;
using Microsoft.AspNetCore.Http;
using System.Security.Principal;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json;
using System.Collections;
using CCLUB.API.Logic;
using fastJSON;
using Microsoft.Extensions.Configuration.UserSecrets;
using CCLUB.API.Models;

namespace CCLUB.API.Controllers.v2
{


    [ApiController]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    //[Route("/api/[controller]")]

    public class tokenController : ControllerBase
    {
        public ITokenService _TokenService;
        //private readonly IAuthService _service;
        public AuthOption _authOptions;
        private readonly string httpOnlyTokenName = "X-RefreshToken";
        // private string password;
        public static object JwtManager { get; private set; }
        public tokenController(ITokenService TokenService, IOptions<AuthOption> authOptionsAccessor)
        //,  IOptions<AuthOption> authOptionsAccessor

        {
            _TokenService = TokenService;
            // _service = service;
            _authOptions = authOptionsAccessor.Value;

        }


     
        [HttpPost("generate-access-token", Name = "GenerateAccessToken")]
        public async Task<IActionResult> GenerateAccessToken([FromBody] AuthUsers user)
        {

            JwtToken tokenResult = new JwtToken();
            try
            {

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (DataIntract.IsBlocked(user.Mobile, user.Signature))
                    return Content(JsonSerializer.Serialize(new ResultMessage() { Success = false, Message = "در حال حاضر دسترسی به سامانه مقدور نیست!", ResultCode = -50 }));


                if (_TokenService.IsValiduser(user))
                {
                    ResultMessage PhoneControl = DataIntract.ControlValidPhone(user.Mobile);
                    if (PhoneControl.ResultCode != 1)
                    {
                        return Content(JsonSerializer.Serialize(new ResultMessage() { Success = false, Message = PhoneControl.Message, ResultCode = -40, Data = PhoneControl.Data }));
                    }

                    tokenResult = await _TokenService.GenerateJwtToken(user.Mobile);
                }

                Response.Cookies.Append(httpOnlyTokenName, tokenResult.RefreshToken, _TokenService.GetCookieOptions());

                IEnumerable<PreviewKeyData> userProfile = DataIntract.GetProfilePreview(user.Mobile);

                return Ok(new ResultMessage<JwtToken>
                {
                    Message = userProfile.ToList().Where(k => k.KeyName == "FirstName").Select(x => x.keyData).FirstOrDefault() + new string(' ', 1) + userProfile.ToList().Where(k => k.KeyName == "Family").Select(x => x.keyData).FirstOrDefault(),
                    Success = true,
                    ResultCode = 1,
                    Data = tokenResult

                });


            }
            catch (Exception ex)
            {
                return Content(JSON.ToJSON(new ResultMessage { Success = false, Data = ex.ToString(), Message = "Execution Code Error!", ResultCode = -10 }, new JSONParameters() { UseExtensions = false }));

            }

        }


        [HttpPost("refresh-token", Name = "RefreshToken")]
        public async Task<IActionResult> RefreshToken([FromBody] TokenRequest tokenRequest)
        {

            if (ModelState.IsValid)
            {
                if (!(Request.Cookies.TryGetValue(httpOnlyTokenName, out var refreshtoken)))
                return Content(JSON.ToJSON(new ResultMessage { Success = false, Data = "", Message = "Refresh token is expired", ResultCode = -30 }, new JSONParameters() { UseExtensions = false }));

                var result = await _TokenService.VerifyAndGenerateToken( tokenRequest, refreshtoken);

                if (result == null)
                {
                    return Content(JSON.ToJSON(new ResultMessage { Success = false, Data = "", Message = "Invalid tokens", ResultCode = -40 }, new JSONParameters() { UseExtensions = false }));

                }
                if (result.Success == false)
                {
                   
                    return Content(JSON.ToJSON(new ResultMessage { Success = false, Data = "", Message = result.Errors[0].ToString(), ResultCode = -60 }, new JSONParameters() { UseExtensions = false }));

                }
                if (result.Success == true)
                {

                    Response.Cookies.Append(httpOnlyTokenName, result.RefreshToken, _TokenService.GetCookieOptions());
                }


                return Ok(result);
            }

            return BadRequest(JSON.ToJSON(new ResultMessage() { Success = false, Message = "Invalid payload", ResultCode = -30 }));



        }

    }
}
