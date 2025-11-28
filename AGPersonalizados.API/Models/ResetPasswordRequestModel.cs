namespace AGPersonalizados.API.Models
{
    public class ResetPasswordRequestModel
    {
        // Necessário para identificar o usuário, pois o token sozinho pode ser insuficiente.
        public string Email { get; set; }

        // O token gerado no GeneratePasswordResetTokenAndSendEmail
        public string Token { get; set; }

        // A nova senha digitada pelo usuário
        public string NewPassword { get; set; }
    }
}