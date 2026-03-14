using WebApplicationAssetManagement.Models;

namespace WebApplicationAssetManagement.Repository
{
    public interface ILoginRepository
    {
        public Login AuthenticateUser(string username, string password);
    }
}
