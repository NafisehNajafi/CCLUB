using CClub.API.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.Data;
using Dapper;
using System.Collections.Generic;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CCLUB.API.Models;
using CCLUB.API.Logic;
using Azure.Core;
using Newtonsoft.Json.Linq;

namespace CClub.API.Services
{
    public interface ITokenService
    {

        bool IsValiduser(AuthUsers authUser);

        string GetUserInfo(AuthUsers authUser);
        Task<JwtToken> GenerateJwtToken(string mobile);

        CookieOptions GetCookieOptions();

        Task<JwtToken> VerifyAndGenerateToken(TokenRequest tokenRequest, string refreshToken);

        //Task<Tuple<string, string>> GenerateTokensAsync(int userId);
        //Task<ValidateRefreshTokenResponse> ValidateRefreshTokenAsync(RefreshTokenRequest refreshTokenRequest);
        //Task<bool> RemoveRefreshTokenAsync(User user);

    }


    public class TokenService : ITokenService
    {
        private IConfiguration _config;
        private AuthOption _authOptions;
  
        public TokenService(IConfiguration Config, IOptions<AuthOption> authOptionsAccessor)
        {

            _config = Config;
            _authOptions = authOptionsAccessor.Value;
        }

        public IDbConnection Connection
        {
            get
            {
                return new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            }
        }
        #region JWT
        public  CookieOptions GetCookieOptions()
        {
           
            var cookieOptions = new CookieOptions //httponly cookie
            {
                HttpOnly = true,
                Expires = DateTime.UtcNow.AddDays(_authOptions.HttpOnlyCookieLife),
            };
            return cookieOptions;

        }

        public  async Task<JwtToken> GenerateJwtToken(string Mobile)
        {
            var jwtTokenHandler = new JwtSecurityTokenHandler();


            var key = Encoding.UTF8.GetBytes(_authOptions.SecureKey);

            int Lifetime = _authOptions.AccessTokenLife;
            int RefreshTokenLifetime = _authOptions.RefreshTokenLife;

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim("Id", Mobile),
                    new Claim(ClaimTypes.NameIdentifier, Mobile),
                    //  new Claim(JwtRegisteredClaimNames.Sub, user.Password),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                }),

                Expires = DateTime.UtcNow.AddMinutes(Lifetime),//DateTime.UtcNow.AddSeconds(180),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = jwtTokenHandler.CreateToken(tokenDescriptor);
            var jwtToken = await Task.Run(() => jwtTokenHandler.WriteToken(token));

            var refreshToken = new RefreshToken()
            {
                Mobile = Mobile,
                AddedDate = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddMinutes(RefreshTokenLifetime), //DateTime.UtcNow.AddMonths(6),
                Token = RandomString(35) + Guid.NewGuid(),
                IsUsed = false,
                IsRevoked = false,
                JwtId=token.Id
            };


            ResultMessage<RefreshToken> result= await DataIntract.SetToken(refreshToken);

            result.Data = refreshToken;


            return new JwtToken()
            {
                Token = jwtToken,
                RefreshToken = refreshToken.Token,
                TokenExpiry = (DateTime)tokenDescriptor.Expires,
            };


        }



        public async Task<JwtToken> VerifyAndGenerateToken(TokenRequest tokenRequest, string refreshToken)
        {
            var jwtTokenHandler = new JwtSecurityTokenHandler();

            var secureKey = Encoding.UTF8.GetBytes(_authOptions.SecureKey);


            var tokenValidationParameters = new TokenValidationParameters
            {
                //ValidateAudience = false, //you might want to validate the audience and issuer depending on your use case
                //ValidateIssuer = false,
                //ValidateIssuerSigningKey = true,
                //IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("the server key used to sign the JWT token is here, use more than 16 chars")),
                //ValidateLifetime = false //here we are saying that we don't care about the token's expiration date

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(secureKey),
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = false,
                RequireExpirationTime = true,
                ClockSkew = TimeSpan.Zero

            };




            try
            {
                // Validation 1 - Validation JWT token format


                var tokenInVerification = jwtTokenHandler.ValidateToken(tokenRequest.Token, tokenValidationParameters, out var validatedToken);

                // Validation 2 - Validate encryption alg
                if (validatedToken is JwtSecurityToken jwtSecurityToken)
                {
                    var result = jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase);

                    if (result == false)
                    {
                        return null;
                    }
                }

                //Validation 3 - validate expiry date
                var utcExpiryDate = long.Parse(tokenInVerification.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Exp).Value);

                var expiryDate = UnixTimeStampToDateTime(utcExpiryDate);

                if (expiryDate > DateTime.UtcNow)
                {
                    return new JwtToken()
                    {
                        Success = false,
                        Errors = new List<string>() {
                            "Token has not yet expired"
                        }
                    };
                }

                // validation 4 - validate existence of the token
                var storedToken = await DataIntract.GetToken(refreshToken);
                    //_apiDbContext.RefreshTokens.FirstOrDefaultAsync(x => x.Token == refreshToken); //tokenRequest.RefreshToken);

                if (storedToken == null)
                {
                    return new JwtToken()
                    {
                        Success = false,
                        Errors = new List<string>() {
                            "Token does not exist"
                        }
                    };
                }

                // Validation 5 - validate if used
                if (storedToken.IsUsed)
                {
                    return new JwtToken()
                    {
                        Success = false,
                        Errors = new List<string>() {
                            "Token has been used"
                        }
                    };
                }

                // Validation 6 - validate if revoked
                if (storedToken.IsRevoked)
                {
                    return new JwtToken()
                    {
                        Success = false,
                        Errors = new List<string>() {
                            "Token has been revoked"
                        }
                    };
                }

                // Validation 7 - validate the id
                var jti = tokenInVerification.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Jti).Value;

                if (storedToken.JwtId != jti)
                {
                    return new JwtToken()
                    {
                        Success = false,
                        Errors = new List<string>() {
                            "Token doesn't match"
                        }
                    };
                }

                // update current token 

                //storedToken.IsUsed = true;
                //_apiDbContext.RefreshTokens.Update(storedToken);

                DataIntract.setTokenAsUsed(refreshToken);
                //await _apiDbContext.SaveChangesAsync();

                // Generate a new token
                // var dbUser = await _userManager.FindByIdAsync(storedToken.UserId);
                return await GenerateJwtToken( storedToken.Mobile);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Lifetime validation failed. The token is expired."))
                {

                    return new JwtToken()
                    {
                        Success = false,
                        Errors = new List<string>() {
                            "Token has expired please re-login"
                        }
                    };

                }
                else
                {
                    return new JwtToken()
                    {
                        Success = false,
                        Errors = new List<string>() {
                            "Something went wrong."
                        }
                    };
                }
            }
        }



        private static string RandomString(int length)
        {
            var random = new Random();
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, length)
                .Select(x => x[random.Next(x.Length)]).ToArray());
        }


        private static DateTime UnixTimeStampToDateTime(long unixTimeStamp)
        {
            var dateTimeVal = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTimeVal = dateTimeVal.AddSeconds(unixTimeStamp).ToUniversalTime();

            return dateTimeVal;
        }

        //public static UserInfo GetTokenUserRef(ClaimsPrincipal User)
        //{
        //    UserInfo u = new UserInfo();

        //    u.UserName = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("NameIdentifier", StringComparison.OrdinalIgnoreCase)).Value;
        //    //  u.Lang = User.Claims.ToList().LastOrDefault(x => x.Type.Contains("UserRef", StringComparison.OrdinalIgnoreCase)).Value;

        //    //WE NEED A FUCNTION TO GAIN NAME
        //    // if (u != null && u.UserName.Length > 0)
        //    //u.RealName = Authentication.GetUserInfo(u.UserID).RealName;

        //    return u;
        //}


        #endregion

        public string GetUserInfo(AuthUsers authUser)
        {
            try
            {
                using (IDbConnection con = Connection)
                {

                    string sQuery = "[gnr].[getUserInfo]";
                    con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Username", authUser.Mobile);
                    param.Add("@PassWord", authUser.ConfirmCode);

                    var result = con.ExecuteScalar<string>(sQuery, param, commandType: CommandType.StoredProcedure);

                    return result;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public bool IsValiduser(AuthUsers authUser)
        {
            try
            {
                using (IDbConnection con = Connection)
                {

                    string sQuery = "[gnr].[IsValidUser]";
                    con.Open();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@Username", authUser.Mobile);
                    param.Add("@OTP", authUser.ConfirmCode);

                    var result = con.ExecuteScalar<Boolean>(sQuery, param, commandType: CommandType.StoredProcedure);

                    return result;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }



     

    }


}