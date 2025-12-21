using Extranet_API.IRepo;
using Extranet_API.Model;
using Extranet_API.Repo;
using Extranet_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace Extranet_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly EmpRepo _empRepo;
        private readonly IEmprepo _Repo;
        private readonly JWT _jwt;

        public LoginController(EmpRepo empRepo, JWT jwt, IEmprepo repo)
        {
            _empRepo = empRepo;
            _jwt = jwt;
            _Repo = repo;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginModel model)
        {
            TwoFactorSetupResponse qrdata = null;

            Loginresponse loginresponse = new Loginresponse();
            var data = _empRepo.Login(model);
            if (data == null || !data.Any())
                return Unauthorized();
            var token = _jwt.GenerateToken(model.email);
            if (!data.FirstOrDefault().isQrCode)
            {
                qrdata = await _empRepo.GenerateSetup(model.email);
                _empRepo.UpdateIsQrCodeFlag(model.email);
            }


            return Ok(new Loginresponse
            {
                email = data.FirstOrDefault().email,
                Empid = data.FirstOrDefault().Empid,
                contact = data.FirstOrDefault().contact,
                name = data.FirstOrDefault().name,
                Filename = data.FirstOrDefault().Filename,
                img = data.FirstOrDefault().img,
                salary = data.FirstOrDefault().salary,
                token = token,
                QrCodeUri = qrdata?.QrCodeUri,         // ✅ Safe access
                QrCodeImage = qrdata?.QrCodeImage
            });

        }
        [HttpPost("Addemp")]
        public async Task<IActionResult> Addemp(Loginresponse model)
        {
            var data = await _empRepo.addemp(model);
            return data > 0 ? Ok(data) : NotFound();

        }
        [HttpPost("UpdateUser")]
        public async Task<IActionResult> UpdateUser(Loginresponse model)
        {
            var data = await _empRepo.UpdateUser(model);
            return data == "Sucess" ? Ok(1) : Ok(0);

        }
        [HttpGet("empdata")]
        [Authorize]
        public async Task<IActionResult> empdata(int id)
        {
            var data = await _empRepo.empdata(id);
            return data == null ? NotFound() : Ok(data);
        }
        [HttpPost("registeruser")]
        public async Task<IActionResult> Register(LoginModel model)
        {
            var data = await _Repo.Register(model);
            return data == null ? NotFound() : Ok(data);
        }
        [HttpPost("Verify")]
        public async Task<IActionResult> Verify(verifycode model)
        {
            var data = await _Repo.VerifyCode("mehmoodansari2008@gmail.com", model.code);
            return data == false ? Ok(1) : Ok(1);
        }
        //[HttpPost("UpdateUser")]
        //public async Task<IActionResult> UpdateUser1(EmployeeUpdateModel userinfo)
        //{
        //    try
        //    {
        //        string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "UploadedFiles");
        //        if (!Directory.Exists(uploadFolder))
        //            Directory.CreateDirectory(uploadFolder);

        //        string profilePath = "";
        //        if (!string.IsNullOrEmpty(userinfo.ProfileBase64))
        //        {
        //            profilePath = Path.Combine(uploadFolder, userinfo.ProfileImageName);
        //            System.IO.File.WriteAllBytes(profilePath, Convert.FromBase64String(userinfo.ProfileBase64));
        //        }

        //        // 🔸 Save documents and build XML
        //        List<string> docPaths = new List<string>();
        //        if (userinfo.DocumentImages != null)
        //        {
        //            foreach (var doc in userinfo.DocumentImages)
        //            {
        //                var docPath = Path.Combine(uploadFolder, doc.FileName);
        //                System.IO.File.WriteAllBytes(docPath, Convert.FromBase64String(doc.Base64));
        //                docPaths.Add(docPath);
        //            }
        //        }

        //        // 🔸 Convert to XML
        //        //string xmlData = "<Documents>";
        //        //foreach (var path in docPaths)
        //        //{
        //        //    xmlData += $"<Document><Path>{System.Security.SecurityElement.Escape(path)}</Path></Document>";
        //        //}
        //        //xmlData += "</Documents>";
        //        return Ok(0);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(0);
        //    }
        //}
        [HttpPost("UpdateUser1")]
        public IActionResult UpdateUser([FromBody] EmployeeUpdateModel userinfo)
        {
            try
            {
                string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "UploadedFiles");
                if (!Directory.Exists(uploadFolder))
                    Directory.CreateDirectory(uploadFolder);

                // 🔹 Save profile image
                string profilePath = "";
                if (!string.IsNullOrEmpty(userinfo.ProfileBase64))
                {
                    profilePath = Path.Combine(uploadFolder, userinfo.ProfileImageName);
                    System.IO.File.WriteAllBytes(profilePath, Convert.FromBase64String(userinfo.ProfileBase64));
                }

                // 🔹 Save documents
                List<string> docPaths = new List<string>();
                if (userinfo.DocumentImages != null)
                {
                    foreach (var doc in userinfo.DocumentImages)
                    {
                        var docPath = Path.Combine(uploadFolder, doc.FileName);
                        System.IO.File.WriteAllBytes(docPath, Convert.FromBase64String(doc.Base64));
                        docPaths.Add(docPath);
                    }
                }

                // 🔹 Build XML using XmlWriter
                var settings = new XmlWriterSettings { OmitXmlDeclaration = true, Indent = true };
                var sb = new StringBuilder();

                using (var writer = XmlWriter.Create(sb, settings))
                {
                    writer.WriteStartElement("Documents");
                    foreach (var path in docPaths)
                    {
                        writer.WriteStartElement("Document");
                        writer.WriteElementString("Path", path);
                        writer.WriteEndElement();
                    }
                    writer.WriteEndElement();
                }

                string xmlData = sb.ToString();

                // 🔹 Call stored procedure
                using (SqlConnection conn = new SqlConnection("YourConnectionString"))
                using (SqlCommand cmd = new SqlCommand("sp_UpdateEmployee", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Name", userinfo.Name);
                    cmd.Parameters.AddWithValue("@ProfilePath", profilePath);
                    cmd.Parameters.AddWithValue("@DocumentsXML", xmlData);

                    conn.Open();
                    int result = cmd.ExecuteNonQuery();
                    return Ok(result > 0 ? 1 : 0);
                }
            }
            catch (Exception)
            {
                return Ok(0);
            }

        }
        [HttpPost("UploadBase64")]
        public IActionResult UploadBase64([FromBody] ImageUploadDto model)
        {
            if (string.IsNullOrEmpty(model.Base64))
                return BadRequest();

            byte[] imageBytes = Convert.FromBase64String(model.Base64);

            string ext = Path.GetExtension(model.FileName);
            string uniqueName = $"{model.UserId}_{Guid.NewGuid()}{ext}";

            string folder = Path.Combine(Directory.GetCurrentDirectory(),
                                         "wwwroot/uploads");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string fullPath = Path.Combine(folder, uniqueName);
            System.IO.File.WriteAllBytes(fullPath, imageBytes);

            string dbPath = "/uploads/" + uniqueName;
            // Save dbPath in DB

            return Ok(dbPath);
        }
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            string folderPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot/uploads"
            );

            if (!Directory.Exists(folderPath))
                return Ok(new List<string>());

            var files = Directory.GetFiles(folderPath);

            var imagePaths = files.Select(file =>
                "/uploads/" + Path.GetFileName(file)
            ).ToList();

            return Ok(imagePaths);
        }

    }
}
