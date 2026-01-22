namespace APIConnect.Entities
{
    public class User
    {
        public Guid Id { get; set; }    
        public string Username { get; set; } = string.Empty;
        public string PasswordHas { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string RefreshToke { set ; get; } = string.Empty;    
        public DateTime RefreshTokenExpiry { get; set; } 
    }
}
