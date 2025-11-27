namespace AGPersonalizados.API.Controllers
{
    public class ResetPasswordRequestModel
    {
        public string? NewPassword;

        public string? Token;
        public string Email { get;  set; }
    }
}