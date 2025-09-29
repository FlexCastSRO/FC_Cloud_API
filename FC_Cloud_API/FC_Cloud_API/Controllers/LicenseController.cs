using Microsoft.AspNetCore.Mvc;


using FC_Cloud_API.Models;

namespace FC_Cloud_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LicenseController : ControllerBase
    {
        static private List<License> licenses = new List<License>()
        {
            new License() { IsPermanent = true, ApplicationGUID = "hbl_app_guid", EndDate = new DateTime(2030, 12, 31) }
        };

        [HttpGet("{applicationGuid}")]
        public ActionResult<License> GetLicense(string applicationGuid)
        {
            var license = licenses.FirstOrDefault(x => x.ApplicationGUID == applicationGuid);

            if (license == null)
            {
                return NotFound();
            }

            return Ok(license);
        }
    }
}
