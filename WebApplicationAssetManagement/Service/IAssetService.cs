using Microsoft.AspNetCore.Mvc;
using WebApplicationAssetManagement.Models;
using WebApplicationAssetManagement.ViewModel;

namespace WebApplicationAssetManagement.Service
{
    public interface IAssetService
    {
        public Task<ActionResult<IEnumerable<AssetType>>> GetAllAssetTypes();
        public Task<ActionResult<IEnumerable<AssetDefinition>>> GetAllAssetDefinitions();
        public Task<int> AddAssetDefinitionReturnId(AssetDefinition assetDefinition);
        public Task<ActionResult<AssetDefinition>> EditAssetDefinition(int id, AssetDefinition assetDefinition);
        public Task<ActionResult<IEnumerable<AssetDefinitionViewModel>>> GetAssetDefinitionsWithTypeNameService();
        public Task<bool> RemoveAssetDefinition(int id);
    }
}
