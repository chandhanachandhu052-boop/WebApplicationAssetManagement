using Microsoft.AspNetCore.Mvc;
using WebApplicationAssetManagement.Models;

namespace WebApplicationAssetManagement.Repository
{
    public interface IVendorRepository
    {
        Task<ActionResult<IEnumerable<Vendor>>> GetAllVendors();

        Task<ActionResult<Vendor>> GetVendorById(int id);

        Task<int> InsertVendorReturnId(Vendor vendor);

        Task<ActionResult<Vendor>> UpdateVendor(int id, Vendor vendor);

        Task<bool> DeleteVendor(int id);
    }
}
