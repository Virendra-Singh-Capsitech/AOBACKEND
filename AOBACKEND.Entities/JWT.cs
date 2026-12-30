using System;
using System.Collections.Generic;
using System.Text;

namespace AOBACKEND.Entities
{
    public class JwtToken
    {
        public string SecretKey { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public int ExpiryInMinutes { get; set; }
    }
}
