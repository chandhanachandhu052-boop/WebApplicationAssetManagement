using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationAssetManagement.Models;
using WebApplicationAssetManagement.ViewModel;

namespace WebApplicationAssetManagement.Repository
{
    public class AssetRepositoryImpl:IAssetRepository
    {
        private readonly AssetmanagementContext _context;

        // Dependency Injection of the DbContext
        public AssetRepositoryImpl(AssetmanagementContext context)
        {
            _context = context;
        }

        #region 1 - Select All Asset Types
        // Get all Asset type
        public async Task<ActionResult<IEnumerable<AssetType>>> SelectAllAssetTypes()
        {
            if (_context != null)
            {
                return await _context.AssetTypes.ToListAsync();
            }
            return null;
        }
        #endregion

        #region 2 - Select All Asset Definitions (with AssetType)
        //Get all Asset Definition
        public async Task<ActionResult<IEnumerable<AssetDefinition>>> SelectAllAssetDefinitions()
        {
            if (_context != null)
            {
                // Includes the related AssetType data as specified in Module B [cite: 78]
                return await _context.AssetDefinitions
                    .Include(ad => ad.AssetType)
                    .ToListAsync();
            }
            return null;
        }
        #endregion

        #region 3 - Insert Asset Definition and Return ID
        //Insert AssetDefinition
        public async Task<int> InsertAssetDefinitionReturnId(AssetDefinition assetDefinition)
        {
            try
            {
                if (_context != null)
                {
                    await _context.AssetDefinitions.AddAsync(assetDefinition);
                    await _context.SaveChangesAsync();
                    return assetDefinition.AssetDefinitionId;
                }
            }
            catch (Exception)
            {
                return 0;
            }
            return 0;
        }
        #endregion

        #region 4 - Update Asset Definition
        //Update AssetDefinition
        public async Task<ActionResult<AssetDefinition>> UpdateAssetDefinition(int id, AssetDefinition assetDefinition)
        {
            if (id != assetDefinition.AssetDefinitionId)
            {
                throw new ArgumentException("ID mismatch");
            }

            var existingAsset = await _context.AssetDefinitions.FindAsync(id);
            if (existingAsset == null)
            {
                throw new ArgumentException("Asset Definition not found");
            }

            // Updates existing entity with new values from the client [cite: 112]
            _context.Entry(existingAsset).CurrentValues.SetValues(assetDefinition);
            await _context.SaveChangesAsync();

            return existingAsset;
        }
        #endregion

        #region 5 - Get Asset Definition Details using ViewModel
        public async Task<ActionResult<IEnumerable<AssetDefinitionViewModel>>> GetAssetDefinitionsWithTypeName()
        {
            if (_context != null)
            {
                // Using LINQ Join to ensure parent-child relations [cite: 105]
                return await (from ad in _context.AssetDefinitions
                              join at in _context.AssetTypes on ad.AssetTypeId equals at.AssetTypeId
                              select new AssetDefinitionViewModel
                              {
                                  AssetDefinitionId = ad.AssetDefinitionId,
                                  AssetName = ad.AssetName,
                                  AssetTypeId = ad.AssetTypeId,
                                  AssetTypeName = at.AssetTypeName
                              }).ToListAsync();
            }
            return null;
        }
        #endregion

        #region 6 - Delete Asset Definition
        //Delete Asset Definition
        public async Task<bool> DeleteAssetDefinition(int id)
        {
            if (_context != null)
            {
                var asset = await _context.AssetDefinitions.FindAsync(id);
                if (asset != null)
                {
                    _context.AssetDefinitions.Remove(asset);
                    await _context.SaveChangesAsync();
                    return true;
                }
            }
            return false;
        }
        #endregion
    }
}
