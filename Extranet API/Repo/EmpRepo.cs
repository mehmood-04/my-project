using Extranet_API.Model;
using Microsoft.Data.SqlClient;
using Dapper;
using System.Data;
using System.Reflection;
using System.Text.RegularExpressions;
using Extranet_API.IRepo;
using OtpNet;
using QRCoder;
using static QRCoder.PayloadGenerator;
using System.Security.Cryptography.Pkcs;

namespace Extranet_API.Repo
{
    public class EmpRepo : IEmprepo
    {
        private readonly IEmprepo _Repo;
        private readonly string _connectionString;
        private readonly IWebHostEnvironment _env;
        public EmpRepo(IConfiguration configuration, IWebHostEnvironment env)
        {
            _env = env;
            _connectionString = configuration.GetConnectionString("dbconn");
        }
        public IEnumerable<Loginresponse> Login(LoginModel model)
        {
            using var connection = new SqlConnection(_connectionString);
            return connection.Query<Loginresponse>("login", new
            {
                email = model.email,
                password = model.password,
            },
            commandType: CommandType.StoredProcedure);
        }

        public async Task<int> addemp(Loginresponse model)
        {
            try
            {
                int row;
                var img = imageuploader(model.Filename, model.Imgbase64);
                using var connection = new SqlConnection(_connectionString);
                row = await connection.ExecuteAsync("addemp", new
                {
                    Name = model.name,
                    Email = model.email,
                    Salary = model.salary,
                    Contact = model.contact,
                    ImgPath = img,
                },
                commandType: CommandType.StoredProcedure);
                return row;
            }
            catch
            {
                throw new Exception();
            }
        }

        public async Task<Loginresponse> empdata(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<Loginresponse>("getempdata", new
            {
                id = id,
            },

            commandType: CommandType.StoredProcedure);
        }

        public string imageuploader(string filename, string base64)
        {
            var base64Data = Regex.Match(base64, @"data:image/(?<type>.+?),(?<data>.+)").Groups["data"].Value;
            byte[] imageBytes = Convert.FromBase64String(base64Data);

            var imageName = filename;
            var imagePath = Path.Combine(_env.WebRootPath, "images");

            if (!Directory.Exists(imagePath))
                Directory.CreateDirectory(imagePath);

            var fullPath = Path.Combine(imagePath, imageName);
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
            System.IO.File.WriteAllBytes(fullPath, imageBytes);

            var dbImagePath = "/images/" + imageName; // save this to DB
            return dbImagePath;
        }


        public async Task<string> Register(LoginModel model)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteScalarAsync<string>("RegisterUser", new
            {
                Email = model.email,
                Password = model.password,
            },

            commandType: CommandType.StoredProcedure);
        }

        public async Task<TwoFactorSetupResponse> GenerateSetup(string email)
        {
            // Generate a random secret key
            var secretKeyBytes = KeyGeneration.GenerateRandomKey(20);
            var secretKey = Base32Encoding.ToString(secretKeyBytes);

            // Save the secret key to your database associated with the user
            SaveUserSecretKey(email, secretKey); // Implement this securely

            // Generate QR code URI
            string issuer = "https://localhost:7079"; // Replace with your app name
            string qrCodeUri = $"otpauth://totp/{issuer}:{email}?secret={secretKey}&issuer={issuer}";

            // Generate QR code image
            var qrGenerator = new QRCodeGenerator();
            var qrCodeData = qrGenerator.CreateQrCode(qrCodeUri, QRCodeGenerator.ECCLevel.Q);
            var svgQrCode = new SvgQRCode(qrCodeData);
            string svgImage = svgQrCode.GetGraphic(5); // You can adjust the pixel size

            return new TwoFactorSetupResponse
            {
                QrCodeUri = qrCodeUri,
                QrCodeImage = svgImage // ✅ Use this in Angular
            };

        }

        public async Task<string> SaveUserSecretKey(string email, string secretKey)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteScalarAsync<string>("SaveSecretKey", new
            {
                Email = email,
                SecretKey = secretKey,
            },

            commandType: CommandType.StoredProcedure);
        }

        public async Task<string> UpdateIsQrCodeFlag(string email)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteScalarAsync<string>("UpdateIsQrCode", new
            {
                Email = email
            },

            commandType: CommandType.StoredProcedure);
        }


      public async  Task<bool> VerifyCode(string Email, string code)
        {
            var secretKey = await GetUserSecret(Email); // Implement this securely

            if (string.IsNullOrEmpty(secretKey))
                return false;

            var totp = new Totp(Base32Encoding.ToBytes(secretKey));
            return totp.VerifyTotp(code, out long timeStepMatched, VerificationWindow.RfcSpecifiedNetworkDelay);
        }

       public async Task<string> GetUserSecret(string email)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteScalarAsync<string>("GetSecretKey", new
            {
                Email = email,
            },
            commandType: CommandType.StoredProcedure);
        }
        public string adddata(string data) {
            return "hello";
        }

        public async Task<string> UpdateUser(Loginresponse model)
        {
            try
            {
                var img = imageuploader(model.Filename, model.Imgbase64);
                using var connection = new SqlConnection(_connectionString);
                 return await connection.ExecuteScalarAsync<string>("UpdateUser", new
                {
                    Name = model.name,
                    Email = model.email,
                    Salary = model.salary,
                    Contact = model.contact,
                    ImgPath = img,
                    EmpId=model.Empid,
                },
                commandType: CommandType.StoredProcedure);
            }
            catch
            {
                throw new Exception();
            }
        }
    }
}


