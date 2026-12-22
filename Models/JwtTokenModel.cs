using Newtonsoft.Json;

namespace FmtMauiBallistic.Models
{
    public class JwtTokenModel
    {
        [JsonProperty(PropertyName = "access_token")]
        public string AccessToken { get; set; }

        [JsonProperty(PropertyName = "token_type")]
        public string TokenType { get; set; }

        [JsonProperty(PropertyName = "expires_in")]
        public int ExpiresIn { get; set; }

        [JsonProperty(PropertyName = "username")]
        public string UserName { get; set; }

        [JsonProperty(PropertyName = ".issued")]
        public DateTime issued { get; set; }

        [JsonProperty(PropertyName = ".expires")]
        public DateTime ExpiresOn { get; set; }
    }
}
