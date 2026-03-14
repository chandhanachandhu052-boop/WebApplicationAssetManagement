using Microsoft.AspNetCore.Mvc;
using WebApplicationAssetManagement.Models;
using WebApplicationAssetManagement.Repository;
using WebApplicationAssetManagement.ViewModel;

namespace WebApplicationAssetManagement.Service
{
    public class AssetServiceImpl:IAssetService
    {
        // Field
        private readonly IAssetRepository _assetRepository;

        // Constructor injection of repository 
        public AssetServiceImpl(IAssetRepository assetRepository)
        {
            _assetRepository = assetRepository;
        }

        #region 1 - Add Asset Definition Return Id
        // add new asset deinition service layer
        public async Task<int> AddAssetDefinitionReturnId(AssetDefinition assetDefinition)
        {
            return await _assetRepository.InsertAssetDefinitionReturnId(assetDefinition);
        }
        #endregion

        #region 2 - Edit Asset Definition
        // update asset definition in service layer
        public async Task<ActionResult<AssetDefinition>> EditAssetDefinition(int id, AssetDefinition assetDefinition)
        {
            return await _assetRepository.UpdateAssetDefinition(id, assetDefinition);
        }
        #endregion

        #region 3 - Get All Asset Definitions
        //Access all asset definition in service layer
        public async Task<ActionResult<IEnumerable<AssetDefinition>>> GetAllAssetDefinitions()
        {
            return await _assetRepository.SelectAllAssetDefinitions();
        }
        #endregion

        #region 4 - Get All Asset Types
        // get all assettype in service layer
        public async Task<ActionResult<IEnumerable<AssetType>>> GetAllAssetTypes()
        {
            return await _assetRepository.SelectAllAssetTypes();
        }
        #endregion

        #region 5 - Get Asset Definitions with Type Name Service
        //get acessdefinition view model in service layer
        public async Task<ActionResult<IEnumerable<AssetDefinitionViewModel>>> GetAssetDefinitionsWithTypeNameService()
        {
            return await _assetRepository.GetAssetDefinitionsWithTypeName();
        }
        #endregion

        #region 6 - Remove Asset Definition
        // delete assetdefinition
        public async Task<bool> RemoveAssetDefinition(int id)
        {
            return await _assetRepository.DeleteAssetDefinition(id);
        }
        #endregion
    }
}
