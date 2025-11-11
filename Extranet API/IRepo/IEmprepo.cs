using Extranet_API.Model;

namespace Extranet_API.IRepo
{
    public interface IEmprepo
    {
        Task<string> Register(LoginModel model);
        Task<TwoFactorSetupResponse> GenerateSetup(string email);
        Task<string> SaveUserSecretKey(string email,string secretKey);
        Task<string> UpdateIsQrCodeFlag(string email);
        Task<bool> VerifyCode(string Email, string code);
        Task<string> GetUserSecret(string email);
        Task<string> UpdateUser(Loginresponse model);
    }
}
