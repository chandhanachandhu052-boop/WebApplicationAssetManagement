using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplicationAssetManagement.Models;
using WebApplicationAssetManagement.Service;

namespace WebApplicationAssetManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendorController : ControllerBase
    {
        private readonly IVendorService _vendorService;

        public VendorController(IVendorService vendorService)
        {
            _vendorService = vendorService;
        }

        // GET: api/vendor
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Vendor>>> GetAllVendors()
        {
            return await _vendorService.GetAllVendors();
        }

        // GET: api/vendor/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Vendor>> GetVendorById(int id)
        {
            var vendor = await _vendorService.GetVendorById(id);

            if (vendor == null)
                return NotFound();

            return vendor;
        }

        // POST: api/vendor
        [HttpPost]
        public async Task<ActionResult<int>> AddVendor(Vendor vendor)
        {
            var id = await _vendorService.AddVendor(vendor);

            return Ok(id);
        }

        // PUT: api/vendor/5
        [HttpPut("{id}")]
        public async Task<ActionResult<Vendor>> UpdateVendor(int id, Vendor vendor)
        {
            if (id != vendor.VendorId)
                return BadRequest();

            return await _vendorService.UpdateVendor(id, vendor);
        }

        // DELETE: api/vendor/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteVendor(int id)
        {
            var result = await _vendorService.DeleteVendor(id);

            if (!result)
                return NotFound();

            return Ok(result);
        }
    }
}
