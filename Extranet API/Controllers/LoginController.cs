using Extranet_API.IRepo;
using Extranet_API.Model;
using Extranet_API.Repo;
using Extranet_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Runtime.InteropServices;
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

        public LoginController(EmpRepo empRepo,JWT jwt,IEmprepo repo)
        {
            _empRepo = empRepo;
            _jwt = jwt;
            _Repo = repo;
        }

        [HttpPost("login")]
        public async Task <IActionResult> Login(LoginModel model)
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
                Empid= data.FirstOrDefault().Empid,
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
        public async Task<IActionResult> Addemp(Loginresponse model) {
            var data =await _empRepo.addemp(model);
            return data > 0 ? Ok(data) : NotFound();

        }
        [HttpGet("empdata")]
        [Authorize]
        public async Task<IActionResult> empdata(int id)
        {
            var data =await _empRepo.empdata( id);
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
            var data = await _Repo.VerifyCode("mehmoodansari2008@gmail.com",model.code);
            return data == false ? Ok(0) : Ok(1);
        }
    }
}

