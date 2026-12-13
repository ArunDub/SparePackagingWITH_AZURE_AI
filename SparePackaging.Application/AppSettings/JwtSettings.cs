using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Application.AppSettings
{
    public class JwtSettings
    { 
        public string SigningKey { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public int AccessTokenExpiryMinutes { get; set; }
        public int RefreshTokenExpiryMinutes { get; set; }
    }    
}
