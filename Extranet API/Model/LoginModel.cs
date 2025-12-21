namespace Extranet_API.Model
{
    public class LoginModel
    {
        public string email { get; set; }
        public string password { get; set; }

    }
    public class Loginresponse
    {
        public int? Empid { get; set; }
        public string? name { get; set; }
        public string? email { get; set; }
        public string? password { get; set; }
        public string? contact { get; set; }
        public string? Filename { get; set; }
        public string? Imgbase64 { get; set; }
        public float? salary { get; set; }
        public string? img { get; set; }
        public string? token { get; set; }
        public bool isQrCode { get; set; }
        public string? QrCodeImage { get; set; }
        public string? QrCodeUri { get; set; }
    }
    public class verifycode {
        public string email { get; set; }
        public string code { get; set; }
    }
    public class EmployeeUpdateModel
    {
        public string Name { get; set; }
        public string ProfileImageName { get; set; }
        public string ProfileBase64 { get; set; }
        public List<DocumentImage> DocumentImages { get; set; }
    }

    public class DocumentImage
    {
        public string FileName { get; set; }
        public string Base64 { get; set; }
    }

    public class ImageUploadDto
    {
        public int UserId { get; set; }
        public string FileName { get; set; }
        public string Base64 { get; set; }
    }

}
