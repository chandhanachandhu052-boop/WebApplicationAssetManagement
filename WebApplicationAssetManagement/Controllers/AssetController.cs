using WebApplicationAssetManagement.Service;
using WebApplicationAssetManagement.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplicationAssetManagement.Models;

namespace WebApplicationAssetManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetController : ControllerBase
    {
        // Field
        private readonly IAssetService _assetService;

        // Constructor Injection
        public AssetController(IAssetService assetService)
        {
            _assetService = assetService;
        }

        #region 1 - Get All Asset Types
        // GET: api/Asset/GetAllAssetTypes
        [HttpGet("GetAllAssetTypes")]
        public async Task<ActionResult<IEnumerable<AssetType>>> GetAllAssetTypes()
        {
            return await _assetService.GetAllAssetTypes();
        }
        #endregion


        #region 2 - Get All Asset Definitions
        // GET: api/Asset/GetAllAssetDefinitions
        [HttpGet("GetAllAssetDefinitions")]
        public async Task<ActionResult<IEnumerable<AssetDefinition>>> GetAllAssetDefinitions()
        {
            return await _assetService.GetAllAssetDefinitions();
        }
        #endregion


        #region 3 - Get Asset Definitions with Type Name
        // GET: api/Asset/GetAssetDefinitionsWithTypeName
        [HttpGet("GetAssetDefinitionsWithTypeName")]
        public async Task<ActionResult<IEnumerable<AssetDefinitionViewModel>>> GetAssetDefinitionsWithTypeName()
        {
            return await _assetService.GetAssetDefinitionsWithTypeNameService();
        }
        #endregion


        #region 4 - Insert Asset Definition
        // POST: api/Asset/AddAssetDefinition
        [HttpPost("AddAssetDefinition")]
        public async Task<ActionResult<int>> AddAssetDefinition([FromBody] AssetDefinition assetDefinition)
        {
            if (assetDefinition == null)
            {
                return BadRequest();
            }

            var assetId = await _assetService.AddAssetDefinitionReturnId(assetDefinition);

            if (assetId == 0)
            {
                return StatusCode(500, "Asset could not be created");
            }

            return Ok(assetId);
        }
        #endregion


        #region 5 - Update Asset Definition
        // PUT: api/Asset/EditAssetDefinition/5
        [HttpPut("EditAssetDefinition/{id}")]
        public async Task<ActionResult<AssetDefinition>> EditAssetDefinition(int id, [FromBody] AssetDefinition assetDefinition)
        {
            try
            {
                var updatedAsset = await _assetService.EditAssetDefinition(id, assetDefinition);
                return updatedAsset;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion


        #region 6 - Delete Asset Definition
        // DELETE: api/Asset/DeleteAssetDefinition/5
        [HttpDelete("DeleteAssetDefinition/{id}")]
        public async Task<ActionResult<bool>> DeleteAssetDefinition(int id)
        {
            var result = await _assetService.RemoveAssetDefinition(id);

            if (!result)
            {
                return NotFound("Asset not found");
            }

            return Ok(true);
        }
        #endregion
    }
}
