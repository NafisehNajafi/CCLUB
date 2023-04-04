using CClub.API.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CCLUB.API.Models
{
    public class JwtToken
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }

        public bool Success { get; set; }
        public DateTime TokenExpiry { get; set; }
        public List<string> Errors { get; set; }
    }
    public class RefreshToken
    {

        public int Id { get; set; }
       
        public string JwtId { get; set; }
        public string Mobile { get; set; }
        public string Token { get; set; }
        public bool IsUsed { get; set; }
        public bool IsRevoked { get; set; }
        public DateTime AddedDate { get; set; }
        public DateTime ExpiryDate { get; set; }


        //[ForeignKey(nameof(UserId))]
        //public AuthUser User { get; set; }
    }


    public class TokenRequest
    {
        [Required]
        public string Token { get; set; }

        //[Required]
        //public string RefreshToken { get; set; }
    }

}
