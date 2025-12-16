using AuthApp.Core.Models.Auth;
using AuthApp.Core.Models.User;
using System.Threading.Tasks;

namespace AuthApp.Services.Interfaces
{
    public interface IAuthService
    {
        Task<UserDetailModel> SignUp(SignUpRequestModel model);
        Task<SignInResponseModel> SignIn(SignInModel model);
        Task<SignInResponseModel> RefreshToken();
    }
}
