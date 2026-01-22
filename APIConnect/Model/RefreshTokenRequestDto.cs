namespace APIConnect.Model
{
    public class RefreshTokenRequestDto
    {
        public Guid Userid { get; set; }
        public string RefreshToken { get; set; } = string.Empty;
    }
}
