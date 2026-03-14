using Microsoft.AspNetCore.Mvc;
using WebApplicationAssetManagement.Models;

namespace WebApplicationAssetManagement.Service
{
    public interface IVendorService
    {
        Task<ActionResult<IEnumerable<Vendor>>> GetAllVendors();

        Task<ActionResult<Vendor>> GetVendorById(int id);

        Task<int> AddVendor(Vendor vendor);

        Task<ActionResult<Vendor>> UpdateVendor(int id, Vendor vendor);

        Task<bool> DeleteVendor(int id);
    }
}
