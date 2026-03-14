using WebApplicationAssetManagement.Models;

namespace WebApplicationAssetManagement.Repository
{
    public class LoginRepositoryImpl
    {
        private readonly AssetmanagementContext _context;

        public LoginRepositoryImpl(AssetmanagementContext context)
        {
            _context = context;
        }

        public Login AuthenticateUser(string username, string password)
        {
            return _context.Logins
                .FirstOrDefault(u => u.Username == username && u.Password == password);
        }
    }
}
