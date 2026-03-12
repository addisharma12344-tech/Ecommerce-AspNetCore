using Ecomm_Project_112.Utility;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Ecomm_Project_112.Areas.Admin.Controllers
{
    [Route("api/Otp")]  
    [ApiController]
    public class OtpController : ControllerBase
    {
        private readonly ISmsService _smsService;
        public OtpController(ISmsService smsService)
        {
            _smsService = smsService;
        }
      
    }
}
