using WebApplicationAssetManagement.ViewModel;
using Microsoft.AspNetCore.Mvc;
using WebApplicationAssetManagement.Models;

namespace WebApplicationAssetManagement.Repository
{
    public interface IAssetRepository
    {

        public Task<ActionResult<IEnumerable<AssetType>>> SelectAllAssetTypes();
        public Task<ActionResult<IEnumerable<AssetDefinition>>> SelectAllAssetDefinitions();
        public Task<int> InsertAssetDefinitionReturnId(AssetDefinition assetDefinition);
        public Task<ActionResult<AssetDefinition>> UpdateAssetDefinition(int id, AssetDefinition assetDefinition);
        public Task<ActionResult<IEnumerable<AssetDefinitionViewModel>>> GetAssetDefinitionsWithTypeName();
        public Task<bool> DeleteAssetDefinition(int id);
    }
}                                            
