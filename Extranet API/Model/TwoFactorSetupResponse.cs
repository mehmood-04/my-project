namespace Extranet_API.Model
{
    public class TwoFactorSetupResponse
    {
        public string SecretKey { get; set; }
        public string QrCodeImage { get; set; }
        public string QrCodeUri { get; set; }


    }
}
