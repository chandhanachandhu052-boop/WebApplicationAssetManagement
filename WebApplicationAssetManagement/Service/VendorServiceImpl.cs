using Microsoft.AspNetCore.Mvc;
using WebApplicationAssetManagement.Models;
using WebApplicationAssetManagement.Repository;

namespace WebApplicationAssetManagement.Service
{
    public class VendorServiceImpl:IVendorService
    {
        private readonly IVendorRepository _vendorRepository;

        public VendorServiceImpl(IVendorRepository vendorRepository)
        {
            _vendorRepository = vendorRepository;
        }

        // Get all vendors
        public async Task<ActionResult<IEnumerable<Vendor>>> GetAllVendors()
        {
            return await _vendorRepository.GetAllVendors();
        }

        // Get vendor by ID
        public async Task<ActionResult<Vendor>> GetVendorById(int id)
        {
            return await _vendorRepository.GetVendorById(id);
        }

        // Add vendor
        public async Task<int> AddVendor(Vendor vendor)
        {
            return await _vendorRepository.InsertVendorReturnId(vendor);
        }

        // Update vendor
        public async Task<ActionResult<Vendor>> UpdateVendor(int id, Vendor vendor)
        {
            return await _vendorRepository.UpdateVendor(id, vendor);
        }

        // Delete vendor
        public async Task<bool> DeleteVendor(int id)
        {
            return await _vendorRepository.DeleteVendor(id);
        }
    }
}
