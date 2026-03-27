using ARSystem.Web.Models.Account;

namespace ARSystem.Web.Services.User
{
    public interface IUserProfileService
    {
        Task<UserProfile> GetUserProfileByUsernameAsync(string username);
    }

}
