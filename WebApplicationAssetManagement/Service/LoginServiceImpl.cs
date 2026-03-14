
using WebApplicationAssetManagement.Models;
using WebApplicationAssetManagement.Repository;

namespace WebApplicationAssetManagement.Service
{
    public class LoginServiceImpl
    {
        private readonly ILoginRepository _repo;

        public LoginServiceImpl(ILoginRepository repo)
        {
            _repo = repo;
        }

        public Login AuthenticateUser(string username, string password)
        {
            return _repo.AuthenticateUser(username, password);
        }

    }
}

