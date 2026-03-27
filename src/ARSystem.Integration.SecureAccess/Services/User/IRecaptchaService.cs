namespace ARSystem.Integration.SecureAccess.Services.User
{
	public interface IRecaptchaService
	{
		Task<bool> VerifyAsync(string token, string expectedAction);
	}
}
