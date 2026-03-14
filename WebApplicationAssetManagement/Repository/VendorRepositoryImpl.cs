using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationAssetManagement.Models;

namespace WebApplicationAssetManagement.Repository
{
    public class VendorRepositoryImpl:IVendorRepository
    {
        private readonly AssetmanagementContext _context;

        public VendorRepositoryImpl(AssetmanagementContext context)
        {
            _context = context;
        }

        // Get all vendors
        public async Task<ActionResult<IEnumerable<Vendor>>> GetAllVendors()
        {
            return await _context.Vendors.ToListAsync();
        }

        // Get vendor by ID
        public async Task<ActionResult<Vendor>> GetVendorById(int id)
        {
            var vendor = await _context.Vendors.FindAsync(id);

            if (vendor == null)
                return null;

            return vendor;
        }

        // Insert vendor and return ID
        public async Task<int> InsertVendorReturnId(Vendor vendor)
        {
            await _context.Vendors.AddAsync(vendor);
            await _context.SaveChangesAsync();

            return vendor.VendorId;
        }

        // Update vendor
        public async Task<ActionResult<Vendor>> UpdateVendor(int id, Vendor vendor)
        {
            if (id != vendor.VendorId)
                throw new ArgumentException("Vendor ID mismatch");

            var existingVendor = await _context.Vendors.FindAsync(id);

            if (existingVendor == null)
                throw new ArgumentException("Vendor not found");

            _context.Entry(existingVendor).CurrentValues.SetValues(vendor);

            await _context.SaveChangesAsync();

            return existingVendor;
        }

        // Delete vendor
        public async Task<bool> DeleteVendor(int id)
        {
            var vendor = await _context.Vendors.FindAsync(id);

            if (vendor == null)
                return false;

            _context.Vendors.Remove(vendor);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
