namespace TODO_API_WEEK11.Configuration
{
    public class JwtSettings
    {
        public string Key { get; set; } = string.Empty;

        public string Issuer { get; set; } = string.Empty;

        public string Audience { get; set; } = string.Empty;

        public int DurationInMinutes { get; set; }
    }
}
