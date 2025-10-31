namespace AGPersonalizados.Domain.Entities
{
    public class Login
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string SenhaHash { get; set; }
        //public string? ResetToken { get; set; }
        //public DateTime? ResetTokenExpiration { get; set; }
    }
}