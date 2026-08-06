namespace Infrastructure.TokenServices
{
    public class TokenServiceSettings
    {
        public string Issuer { get; set; }
        public string Key { get; set; }
        public long AccessTokenExpirationInMinutes { get; set; }
        public long RefreshTokenExpirationInHours { get; set; }
    }
}
