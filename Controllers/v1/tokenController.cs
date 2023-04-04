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

namespace CCLUB.API.Controllers.v1
{


    [ApiController]
    [Route("api/[controller]")]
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


        [HttpPost]
        public IActionResult Get([FromBody] AuthUsers user)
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

                // password = _TokenService.GetUserInfo(user);

                // DataIntract.SetVerified(user.Mobile);  //setVerified .... 

                var authClaims = new[]
               {
                    //new Claim(JwtRegisteredClaimNames.Sub, user.ConfirmCode),
                    new Claim(ClaimTypes.NameIdentifier, user.Mobile),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())

                };

                IEnumerable<PreviewKeyData> userProfile = DataIntract.GetProfilePreview(user.Mobile);


                var token = new JwtSecurityToken(
                    issuer: _authOptions.Issuer,
                    audience: _authOptions.Audience,
                    expires: DateTime.Now.AddHours(_authOptions.ExpiresInMinutes),
                    claims: authClaims,
                    signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_authOptions.SecureKey)),
                        SecurityAlgorithms.HmacSha256Signature)
                    );

                var tokenModel = new
                {
                    token = new JwtSecurityTokenHandler().WriteToken(token),
                    expiration = token.ValidTo,
                    //custcode = userProfile.ToList().Where(k=>k.keyname=="CustCode").Select(x=>x.keydata).FirstOrDefault(),
                    username = userProfile.ToList().Where(k => k.KeyName == "FirstName").Select(x => x.keyData).FirstOrDefault() + new string(' ', 1) + userProfile.ToList().Where(k => k.KeyName == "Family").Select(x => x.keyData).FirstOrDefault()
                    // custcode= userProfile.ToList()[0]["CustCode"],
                    // username = userProfile.ToList()[0]["FullName"]

                    //, //,//,
                    //  userRef = token.Payload // , //["UserId"]?.ToString()
                    // userRef= GetUserId(),
                    // userRef2 = this.User.Claims.First(i => i.Type == ClaimTypes.NameIdentifier).Value



                };
                DataIntract.logToken(user.Mobile, user.Signature, tokenModel.token, tokenModel.expiration, user.Platform);
                return Ok(tokenModel);


            }

            return Content(JsonSerializer.Serialize(new ResultMessage() { Success = false, Message = "کد ورود یا شماره همراه شما نادرست است.", ResultCode = -30 }));
            // return Unauthorized();

        }




    }
}
