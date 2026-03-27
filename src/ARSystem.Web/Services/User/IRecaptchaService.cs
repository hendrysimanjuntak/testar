namespace ARSystem.Web.Services.User
{
    public interface IRecaptchaService
    {
        Task<bool> VerifyAsync(string token, string expectedAction);
    }
}
