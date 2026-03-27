using ARSystem.Integration.SecureAccess.Models.Account;

namespace ARSystem.Integration.SecureAccess.Services.User
{
    public interface IUserProfileService
	{
		Task<UserProfile> GetUserProfileByUsernameAsync(string username);
	}

}
