using WebApplicationAssetManagement.Models;
namespace WebApplicationAssetManagement.Service
{
    public interface ILoginService
    {
        Login AuthenticateUser(string username, string password);
    }
}
